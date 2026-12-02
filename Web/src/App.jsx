import { useCallback, useEffect, useState } from 'react';
import {
  ArrowUpRight,
  Boxes,
  CalendarDays,
  ChartNoAxesCombined,
  Check,
  ChevronDown,
  ChevronRight,
  CircleHelp,
  LayoutDashboard,
  LoaderCircle,
  Package,
  Plus,
  Search,
  Sparkles,
  Wallet,
  X
} from 'lucide-react';
import './styles.css';

const numberFormat = new Intl.NumberFormat(undefined, {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2
});

const dateFormat = new Intl.DateTimeFormat(undefined, {
  month: 'short',
  day: 'numeric',
  year: 'numeric',
  timeZone: 'UTC'
});

function formatDate(value) {
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? 'Date unavailable' : dateFormat.format(date);
}

function today() {
  const localDate = new Date();
  localDate.setMinutes(localDate.getMinutes() - localDate.getTimezoneOffset());
  return localDate.toISOString().slice(0, 10);
}

async function getErrorMessage(response) {
  const problem = await response.json().catch(() => null);
  const validationErrors = problem?.errors && Object.values(problem.errors).flat();
  return validationErrors?.join(' ') || problem?.detail || problem?.title || `Request failed (${response.status}).`;
}

function App() {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState('');
  const [search, setSearch] = useState('');
  const [showAddItem, setShowAddItem] = useState(false);

  const loadItems = useCallback(async () => {
    setLoading(true);
    setLoadError('');

    try {
      const response = await fetch('/valuables');
      if (!response.ok) {
        throw new Error(await getErrorMessage(response));
      }

      const valuables = await response.json();
      setItems(Array.isArray(valuables) ? valuables : []);
    } catch (error) {
      setLoadError(error.message || 'Could not load your collection.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadItems();
  }, [loadItems]);

  const totalValue = items.reduce((total, item) => total + Number(item.value || 0), 0);
  const averageValue = items.length ? totalValue / items.length : 0;
  const filteredItems = items.filter((item) =>
    `${item.name} ${item.description || ''}`.toLowerCase().includes(search.trim().toLowerCase())
  );

  async function createItem(item) {
    const response = await fetch('/valuables', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(item)
    });

    if (!response.ok) {
      throw new Error(await getErrorMessage(response));
    }

    const createdItem = await response.json();
    setItems((currentItems) => [createdItem, ...currentItems]);
    setShowAddItem(false);
  }

  const apiStatus = loading ? 'Connecting' : loadError ? 'Offline' : 'Connected';

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <a className="brand" href="#overview" aria-label="Kvitta home">
          <span className="brand-mark"><Package size={19} strokeWidth={2.2} /></span>
          <span>kvitta<span className="brand-period">.</span></span>
        </a>

        <div className="workspace-switcher">
          <span className="workspace-avatar">P</span>
          <span className="workspace-name">Personal space<small>My collection</small></span>
          <ChevronDown size={16} className="workspace-chevron" />
        </div>

        <p className="sidebar-label">Workspace</p>
        <nav className="sidebar-nav" aria-label="Main navigation">
          <a className="nav-link active" href="#overview"><LayoutDashboard size={18} />Overview</a>
          <a className="nav-link" href="#collection"><Boxes size={18} />Collection<span className="nav-count">{items.length}</span></a>
        </nav>

        <div className="sidebar-bottom">
          <div className="sidebar-tip">
            <span className="tip-icon"><Sparkles size={16} /></span>
            <p>Keep track of what matters.</p>
            <span>Everything you own, all in one place.</span>
          </div>
          <a className="nav-link help-link" href="/swagger"><CircleHelp size={18} />API documentation<ArrowUpRight size={14} /></a>
          <div className="account-card">
            <span className="account-avatar">K</span>
            <span className="account-name">Your account<small>Personal workspace</small></span>
            <span className="account-menu" aria-hidden="true">···</span>
          </div>
        </div>
      </aside>

      <div className="main-area">
        <header className="topbar">
          <div className="breadcrumbs"><span>Workspace</span><ChevronRight size={15} /><strong>Overview</strong></div>
          <div className="topbar-right">
            <a className="topbar-docs" href="/swagger">API docs<ArrowUpRight size={13} /></a>
            <span className={`api-status ${loadError ? 'status-offline' : ''}`}>
              <span className={`status-dot ${loading ? 'status-pending' : loadError ? 'status-error' : ''}`} />
              {apiStatus}
            </span>
            <span className="topbar-avatar" aria-label="Personal workspace">K</span>
          </div>
        </header>

        <main className="content" id="overview">
          <div className="page-heading">
            <div>
              <p className="eyebrow">YOUR SPACE</p>
              <h1>Your collection</h1>
              <p className="page-subtitle">A little more organized, one thing at a time.</p>
            </div>
            <button className="primary-button" onClick={() => setShowAddItem(true)} type="button">
              <Plus size={17} />Add an item
            </button>
          </div>

          <section className="stats-grid" aria-label="Collection summary">
            <article className="stat-card">
              <div className="stat-topline"><span>Total purchase value</span><span className="stat-icon icon-mint"><Wallet size={17} /></span></div>
              <strong className="stat-value">{numberFormat.format(totalValue)}</strong>
              <span className="stat-caption">Across your collection</span>
            </article>
            <article className="stat-card">
              <div className="stat-topline"><span>Items tracked</span><span className="stat-icon icon-lilac"><Package size={17} /></span></div>
              <strong className="stat-value">{items.length}</strong>
              <span className="stat-caption">{items.length === 1 ? 'One thing you own' : 'Things you own'}</span>
            </article>
            <article className="stat-card">
              <div className="stat-topline"><span>Average item value</span><span className="stat-icon icon-peach"><ChartNoAxesCombined size={17} /></span></div>
              <strong className="stat-value">{numberFormat.format(averageValue)}</strong>
              <span className="stat-caption">Values shown as entered</span>
            </article>
          </section>

          <section className="collection-panel" id="collection" aria-labelledby="collection-title">
            <div className="collection-header">
              <div>
                <h2 id="collection-title">Your items</h2>
                <p>Everything you’ve added to your collection.</p>
              </div>
              <label className="search-box">
                <Search size={16} aria-hidden="true" />
                <span className="visually-hidden">Search your items</span>
                <input value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Search items" />
              </label>
            </div>

            {loading ? (
              <div className="message-state"><LoaderCircle className="spin" size={22} /><span>Loading your collection…</span></div>
            ) : loadError ? (
              <div className="message-state error-state">
                <span>{loadError}</span>
                <button className="text-button" onClick={loadItems} type="button">Try again</button>
              </div>
            ) : items.length === 0 ? (
              <div className="empty-state">
                <span className="empty-icon"><Package size={23} /></span>
                <h3>A fresh start</h3>
                <p>Your collection is ready when you are. Add your first item to get started.</p>
                <button className="secondary-button" onClick={() => setShowAddItem(true)} type="button"><Plus size={16} />Add your first item</button>
              </div>
            ) : filteredItems.length === 0 ? (
              <div className="message-state">No items match “{search}”.</div>
            ) : (
              <div className="items-table-wrap">
                <table className="items-table">
                  <thead><tr><th>ITEM</th><th>PURCHASE DATE</th><th className="value-heading">VALUE</th></tr></thead>
                  <tbody>
                    {filteredItems.map((item, index) => (
                      <tr key={`${item.name}-${item.purchaseDate}-${index}`}>
                        <td>
                          <div className="item-cell">
                            <span className={`item-icon item-icon-${index % 4}`}><Package size={17} /></span>
                            <span className="item-copy"><strong>{item.name}</strong><small>{item.description || 'No description'}</small></span>
                          </div>
                        </td>
                        <td><span className="purchase-date"><CalendarDays size={15} />{formatDate(item.purchaseDate)}</span></td>
                        <td className="value-cell">{numberFormat.format(Number(item.value || 0))}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}

            {!loading && !loadError && items.length > 0 && (
              <div className="collection-footer"><span><Check size={14} />All caught up</span><span>Showing {filteredItems.length} of {items.length} items</span></div>
            )}
          </section>

          <footer className="page-footer"><span>Made for the things that matter.</span><span><CalendarDays size={14} />Updated just now</span></footer>
        </main>
      </div>

      {showAddItem && <AddItemModal onClose={() => setShowAddItem(false)} onCreate={createItem} />}
    </div>
  );
}

function AddItemModal({ onClose, onCreate }) {
  const [name, setName] = useState('');
  const [purchaseDate, setPurchaseDate] = useState(today());
  const [value, setValue] = useState('');
  const [description, setDescription] = useState('');
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  async function handleSubmit(event) {
    event.preventDefault();
    setSaving(true);
    setError('');

    try {
      await onCreate({
        name: name.trim(),
        purchaseDate: `${purchaseDate}T12:00:00Z`,
        value: Number(value),
        description: description.trim() || null
      });
    } catch (createError) {
      setError(createError.message || 'Could not save this item. Please try again.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="modal-backdrop" onClick={(event) => event.target === event.currentTarget && onClose()} onKeyDown={(event) => event.key === 'Escape' && onClose()}>
      <section className="add-modal" role="dialog" aria-modal="true" aria-labelledby="add-modal-title">
        <div className="modal-heading">
          <div><span className="modal-icon"><Package size={19} /></span><div><h2 id="add-modal-title">Add to your collection</h2><p>Keep the details somewhere safe.</p></div></div>
          <button className="icon-button" onClick={onClose} type="button" aria-label="Close"><X size={18} /></button>
        </div>

        <form onSubmit={handleSubmit}>
          <label className="form-field">Item name<span className="required-mark">*</span>
            <input autoFocus required maxLength={25} value={name} onChange={(event) => setName(event.target.value)} placeholder="e.g. Camera" />
            <small>Up to 25 characters</small>
          </label>
          <div className="form-row">
            <label className="form-field">Purchase date<span className="required-mark">*</span>
              <input type="date" required value={purchaseDate} onChange={(event) => setPurchaseDate(event.target.value)} />
            </label>
            <label className="form-field">Value<span className="required-mark">*</span>
              <input type="number" required min="0" step="0.01" value={value} onChange={(event) => setValue(event.target.value)} placeholder="0.00" />
            </label>
          </div>
          <label className="form-field">Description <span className="optional-label">Optional</span>
            <textarea maxLength={255} rows={3} value={description} onChange={(event) => setDescription(event.target.value)} placeholder="A few details about this item" />
            <small>{description.length}/255 characters</small>
          </label>
          {error && <p className="form-error" role="alert">{error}</p>}
          <div className="modal-actions">
            <button className="secondary-button" onClick={onClose} type="button" disabled={saving}>Cancel</button>
            <button className="primary-button" type="submit" disabled={saving}>
              {saving ? <LoaderCircle className="spin" size={16} /> : <Plus size={16} />}
              {saving ? 'Saving…' : 'Add item'}
            </button>
          </div>
        </form>
      </section>
    </div>
  );
}

export default App;