import { useState, useEffect, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import api from '../services/api';
import styles from './AdminPage.module.css';

const PAGE_SIZE = 20;

// ─────────────────────────────────────────────
// Вкладка: Статистика
// ─────────────────────────────────────────────
const StatsTab = () => {
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get('/Admin/stats')
      .then(r => setStats(r.data))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div className={styles.loading}>Загрузка...</div>;
  if (!stats) return <div className={styles.error}>Ошибка загрузки статистики</div>;

  const cards = [
    { label: 'Пользователей',   value: stats.totalUsers },
    { label: 'Мастеров',        value: stats.totalPerformers },
    { label: 'Компаний',        value: stats.totalBusinesses },
    { label: 'Заказов всего',   value: stats.totalOrders },
    { label: 'Активных заказов',value: stats.activeOrders },
    { label: 'Услуг',           value: stats.totalServices },
    { label: 'Отзывов',         value: stats.totalReviews },
    { label: 'Выручка (завершённые)', value: `${Number(stats.totalRevenue).toLocaleString('ru-RU')} ₽` },
  ];

  return (
    <div className={styles.statsGrid}>
      {cards.map(c => (
        <div key={c.label} className={styles.statCard}>
          <div className={styles.statValue}>{c.value}</div>
          <div className={styles.statLabel}>{c.label}</div>
        </div>
      ))}
    </div>
  );
};

// ─────────────────────────────────────────────
// Вкладка: Пользователи
// ─────────────────────────────────────────────
const UsersTab = () => {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState('');
  const [searchInput, setSearchInput] = useState('');
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState('');

  const load = useCallback(() => {
    setLoading(true);
    api.get('/Admin/users', { params: { search, page, pageSize: PAGE_SIZE } })
      .then(r => { setItems(r.data.items); setTotal(r.data.total); })
      .finally(() => setLoading(false));
  }, [search, page]);

  useEffect(() => { load(); }, [load]);

  const handleSearch = (e) => {
    e.preventDefault();
    setSearch(searchInput);
    setPage(1);
  };

  const changeRole = async (id, role) => {
    try {
      await api.patch(`/Admin/users/${id}/role`, JSON.stringify(role), { headers: { 'Content-Type': 'application/json' } });
      setMsg('Роль обновлена');
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const deleteUser = async (id, name) => {
    if (!window.confirm(`Удалить пользователя «${name}»? Это необратимо.`)) return;
    try {
      await api.delete(`/Admin/users/${id}`);
      setMsg('Пользователь удалён');
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const pages = Math.ceil(total / PAGE_SIZE);

  return (
    <div>
      <form className={styles.searchRow} onSubmit={handleSearch}>
        <input className={styles.searchInput} placeholder="Поиск по имени или email" value={searchInput} onChange={e => setSearchInput(e.target.value)} />
        <button className={styles.btn} type="submit">Найти</button>
      </form>
      {msg && <div className={styles.msg}>{msg}</div>}
      <div className={styles.tableWrap}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th>ID</th><th>Имя</th><th>Email</th><th>Телефон</th><th>Город</th>
              <th>Роль</th><th>Верифицирован</th><th>Мастер</th><th>Дата рег.</th><th>Действия</th>
            </tr>
          </thead>
          <tbody>
            {loading ? (
              <tr><td colSpan={10} className={styles.tdCenter}>Загрузка...</td></tr>
            ) : items.length === 0 ? (
              <tr><td colSpan={10} className={styles.tdCenter}>Нет данных</td></tr>
            ) : items.map(u => (
              <tr key={u.id}>
                <td>{u.id}</td>
                <td>{u.name || '—'}</td>
                <td>{u.email}</td>
                <td>{u.phoneNumber || '—'}</td>
                <td>{u.city || '—'}</td>
                <td>
                  <select
                    className={styles.roleSelect}
                    value={u.role}
                    onChange={e => changeRole(u.id, e.target.value)}
                  >
                    <option value="User">User</option>
                    <option value="Admin">Admin</option>
                  </select>
                </td>
                <td>{u.isVerified ? '✓' : '✗'}</td>
                <td>{u.isPerformer ? '✓' : '—'}</td>
                <td>{new Date(u.createdAt).toLocaleDateString('ru-RU')}</td>
                <td>
                  <button className={styles.btnDanger} onClick={() => deleteUser(u.id, u.name || u.email)}>Удалить</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className={styles.pagination}>
        <span>Всего: {total}</span>
        <button className={styles.btn} disabled={page <= 1} onClick={() => setPage(p => p - 1)}>←</button>
        <span>{page} / {pages || 1}</span>
        <button className={styles.btn} disabled={page >= pages} onClick={() => setPage(p => p + 1)}>→</button>
      </div>
    </div>
  );
};

// ─────────────────────────────────────────────
// Вкладка: Заказы
// ─────────────────────────────────────────────
const statusLabels = {
  Created: 'Создан',
  InProgress: 'В работе',
  Completed: 'Завершён',
  Cancelled: 'Отменён',
};

const OrdersTab = () => {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [statusFilter, setStatusFilter] = useState('');
  const [search, setSearch] = useState('');
  const [searchInput, setSearchInput] = useState('');
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState('');

  const load = useCallback(() => {
    setLoading(true);
    api.get('/Admin/orders', { params: { status: statusFilter || undefined, search, page, pageSize: PAGE_SIZE } })
      .then(r => { setItems(r.data.items); setTotal(r.data.total); })
      .finally(() => setLoading(false));
  }, [statusFilter, search, page]);

  useEffect(() => { load(); }, [load]);

  const handleSearch = (e) => {
    e.preventDefault();
    setSearch(searchInput);
    setPage(1);
  };

  const cancelOrder = async (id) => {
    if (!window.confirm(`Отменить заказ #${id}?`)) return;
    try {
      await api.patch(`/Admin/orders/${id}/cancel`);
      setMsg('Заказ отменён');
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const deleteOrder = async (id) => {
    if (!window.confirm(`Удалить заказ #${id}? Это необратимо.`)) return;
    try {
      await api.delete(`/Admin/orders/${id}`);
      setMsg('Заказ удалён');
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const pages = Math.ceil(total / PAGE_SIZE);

  return (
    <div>
      <div className={styles.filterRow}>
        <form className={styles.searchRow} onSubmit={handleSearch}>
          <input className={styles.searchInput} placeholder="Поиск по клиенту" value={searchInput} onChange={e => setSearchInput(e.target.value)} />
          <button className={styles.btn} type="submit">Найти</button>
        </form>
        <select className={styles.filterSelect} value={statusFilter} onChange={e => { setStatusFilter(e.target.value); setPage(1); }}>
          <option value="">Все статусы</option>
          <option value="Created">Создан</option>
          <option value="InProgress">В работе</option>
          <option value="Completed">Завершён</option>
          <option value="Cancelled">Отменён</option>
        </select>
      </div>
      {msg && <div className={styles.msg}>{msg}</div>}
      <div className={styles.tableWrap}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th>ID</th><th>Клиент</th><th>Мастер</th><th>Услуги</th><th>Статус</th>
              <th>Сумма</th><th>Дата</th><th>Адрес</th><th>Действия</th>
            </tr>
          </thead>
          <tbody>
            {loading ? (
              <tr><td colSpan={9} className={styles.tdCenter}>Загрузка...</td></tr>
            ) : items.length === 0 ? (
              <tr><td colSpan={9} className={styles.tdCenter}>Нет данных</td></tr>
            ) : items.map(o => (
              <tr key={o.id}>
                <td>{o.id}</td>
                <td><div>{o.customerName || '—'}</div><div className={styles.subText}>{o.customerEmail}</div></td>
                <td>{o.performerName || '—'}</td>
                <td className={styles.serviceList}>{o.services?.join(', ')}</td>
                <td><span className={`${styles.badge} ${styles['badge_' + o.status]}`}>{statusLabels[o.status] || o.status}</span></td>
                <td>{Number(o.totalPrice).toLocaleString('ru-RU')} ₽</td>
                <td>{new Date(o.startTime).toLocaleString('ru-RU', { dateStyle: 'short', timeStyle: 'short' })}</td>
                <td className={styles.addressCell}>{o.addressText || '—'}</td>
                <td className={styles.actionCell}>
                  {o.status !== 'Cancelled' && o.status !== 'Completed' && (
                    <button className={styles.btnWarning} onClick={() => cancelOrder(o.id)}>Отменить</button>
                  )}
                  <button className={styles.btnDanger} onClick={() => deleteOrder(o.id)}>Удалить</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className={styles.pagination}>
        <span>Всего: {total}</span>
        <button className={styles.btn} disabled={page <= 1} onClick={() => setPage(p => p - 1)}>←</button>
        <span>{page} / {pages || 1}</span>
        <button className={styles.btn} disabled={page >= pages} onClick={() => setPage(p => p + 1)}>→</button>
      </div>
    </div>
  );
};

// ─────────────────────────────────────────────
// Вкладка: Мастера
// ─────────────────────────────────────────────
const PerformersTab = () => {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState('');

  const load = useCallback(() => {
    setLoading(true);
    api.get('/Admin/performers', { params: { page, pageSize: PAGE_SIZE } })
      .then(r => { setItems(r.data.items); setTotal(r.data.total); })
      .finally(() => setLoading(false));
  }, [page]);

  useEffect(() => { load(); }, [load]);

  const deletePerformer = async (id, name) => {
    if (!window.confirm(`Удалить профиль мастера «${name}»? Пользователь останется, но потеряет статус мастера.`)) return;
    try {
      await api.delete(`/Admin/performers/${id}`);
      setMsg('Профиль мастера удалён');
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const pages = Math.ceil(total / PAGE_SIZE);

  return (
    <div>
      {msg && <div className={styles.msg}>{msg}</div>}
      <div className={styles.tableWrap}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th>ID</th><th>Имя</th><th>Email</th><th>Рейтинг</th><th>Отзывов</th>
              <th>Заказов</th><th>Режим</th><th>Действия</th>
            </tr>
          </thead>
          <tbody>
            {loading ? (
              <tr><td colSpan={8} className={styles.tdCenter}>Загрузка...</td></tr>
            ) : items.length === 0 ? (
              <tr><td colSpan={8} className={styles.tdCenter}>Нет данных</td></tr>
            ) : items.map(p => (
              <tr key={p.id}>
                <td>{p.id}</td>
                <td>{p.name || '—'}</td>
                <td>{p.email}</td>
                <td>{p.rating?.toFixed(1)} ({p.ratingCount})</td>
                <td>{p.ratingCount}</td>
                <td>{p.completedOrdersCount}</td>
                <td>{p.isRemoteWorker ? 'Выездной' : 'Стационарный'}</td>
                <td>
                  <button className={styles.btnDanger} onClick={() => deletePerformer(p.id, p.name || p.email)}>Убрать мастера</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className={styles.pagination}>
        <span>Всего: {total}</span>
        <button className={styles.btn} disabled={page <= 1} onClick={() => setPage(p => p - 1)}>←</button>
        <span>{page} / {pages || 1}</span>
        <button className={styles.btn} disabled={page >= pages} onClick={() => setPage(p => p + 1)}>→</button>
      </div>
    </div>
  );
};

// ─────────────────────────────────────────────
// Вкладка: Компании
// ─────────────────────────────────────────────
const BusinessesTab = () => {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState('');

  const load = useCallback(() => {
    setLoading(true);
    api.get('/Admin/businesses', { params: { page, pageSize: PAGE_SIZE } })
      .then(r => { setItems(r.data.items); setTotal(r.data.total); })
      .finally(() => setLoading(false));
  }, [page]);

  useEffect(() => { load(); }, [load]);

  const deleteBusiness = async (id, name) => {
    if (!window.confirm(`Удалить компанию «${name}»?`)) return;
    try {
      await api.delete(`/Admin/businesses/${id}`);
      setMsg('Компания удалена');
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const pages = Math.ceil(total / PAGE_SIZE);

  return (
    <div>
      {msg && <div className={styles.msg}>{msg}</div>}
      <div className={styles.tableWrap}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th>ID</th><th>Название</th><th>Владелец</th><th>Адрес</th><th>Сотрудников</th><th>Создана</th><th>Действия</th>
            </tr>
          </thead>
          <tbody>
            {loading ? (
              <tr><td colSpan={7} className={styles.tdCenter}>Загрузка...</td></tr>
            ) : items.length === 0 ? (
              <tr><td colSpan={7} className={styles.tdCenter}>Нет данных</td></tr>
            ) : items.map(b => (
              <tr key={b.id}>
                <td>{b.id}</td>
                <td>{b.name}</td>
                <td><div>{b.ownerName || '—'}</div><div className={styles.subText}>{b.ownerEmail}</div></td>
                <td>{b.addressText}</td>
                <td>{b.memberCount}</td>
                <td>{new Date(b.createdAt).toLocaleDateString('ru-RU')}</td>
                <td>
                  <button className={styles.btnDanger} onClick={() => deleteBusiness(b.id, b.name)}>Удалить</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className={styles.pagination}>
        <span>Всего: {total}</span>
        <button className={styles.btn} disabled={page <= 1} onClick={() => setPage(p => p - 1)}>←</button>
        <span>{page} / {pages || 1}</span>
        <button className={styles.btn} disabled={page >= pages} onClick={() => setPage(p => p + 1)}>→</button>
      </div>
    </div>
  );
};

// ─────────────────────────────────────────────
// Вкладка: Услуги
// ─────────────────────────────────────────────
const ServicesTab = () => {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState('');
  const [searchInput, setSearchInput] = useState('');
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState('');

  const load = useCallback(() => {
    setLoading(true);
    api.get('/Admin/services', { params: { search, page, pageSize: PAGE_SIZE } })
      .then(r => { setItems(r.data.items); setTotal(r.data.total); })
      .finally(() => setLoading(false));
  }, [search, page]);

  useEffect(() => { load(); }, [load]);

  const handleSearch = (e) => {
    e.preventDefault();
    setSearch(searchInput);
    setPage(1);
  };

  const toggleService = async (id, isActive) => {
    try {
      await api.patch(`/Admin/services/${id}/toggle`);
      setMsg(`Услуга ${isActive ? 'деактивирована' : 'активирована'}`);
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const deleteService = async (id, title) => {
    if (!window.confirm(`Удалить услугу «${title}»?`)) return;
    try {
      await api.delete(`/Admin/services/${id}`);
      setMsg('Услуга удалена');
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const pages = Math.ceil(total / PAGE_SIZE);

  return (
    <div>
      <form className={styles.searchRow} onSubmit={handleSearch}>
        <input className={styles.searchInput} placeholder="Поиск по названию" value={searchInput} onChange={e => setSearchInput(e.target.value)} />
        <button className={styles.btn} type="submit">Найти</button>
      </form>
      {msg && <div className={styles.msg}>{msg}</div>}
      <div className={styles.tableWrap}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th>ID</th><th>Название</th><th>Мастер</th><th>Категория</th><th>Цена</th>
              <th>Тип</th><th>Статус</th><th>Действия</th>
            </tr>
          </thead>
          <tbody>
            {loading ? (
              <tr><td colSpan={8} className={styles.tdCenter}>Загрузка...</td></tr>
            ) : items.length === 0 ? (
              <tr><td colSpan={8} className={styles.tdCenter}>Нет данных</td></tr>
            ) : items.map(s => (
              <tr key={s.id}>
                <td>{s.id}</td>
                <td>{s.title}</td>
                <td>{s.performerName}</td>
                <td>{s.categoryName}</td>
                <td>{Number(s.price).toLocaleString('ru-RU')} ₽</td>
                <td>{s.isRemote ? 'Выездная' : 'Стационарная'}</td>
                <td><span className={s.isActive ? styles.active : styles.inactive}>{s.isActive ? 'Активна' : 'Скрыта'}</span></td>
                <td className={styles.actionCell}>
                  <button className={styles.btnWarning} onClick={() => toggleService(s.id, s.isActive)}>
                    {s.isActive ? 'Скрыть' : 'Активировать'}
                  </button>
                  <button className={styles.btnDanger} onClick={() => deleteService(s.id, s.title)}>Удалить</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className={styles.pagination}>
        <span>Всего: {total}</span>
        <button className={styles.btn} disabled={page <= 1} onClick={() => setPage(p => p - 1)}>←</button>
        <span>{page} / {pages || 1}</span>
        <button className={styles.btn} disabled={page >= pages} onClick={() => setPage(p => p + 1)}>→</button>
      </div>
    </div>
  );
};

// ─────────────────────────────────────────────
// Вкладка: Отзывы
// ─────────────────────────────────────────────
const ReviewsTab = () => {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState('');

  const load = useCallback(() => {
    setLoading(true);
    api.get('/Admin/reviews', { params: { page, pageSize: PAGE_SIZE } })
      .then(r => { setItems(r.data.items); setTotal(r.data.total); })
      .finally(() => setLoading(false));
  }, [page]);

  useEffect(() => { load(); }, [load]);

  const deleteReview = async (id) => {
    if (!window.confirm(`Удалить отзыв #${id}?`)) return;
    try {
      await api.delete(`/Admin/reviews/${id}`);
      setMsg('Отзыв удалён');
      load();
    } catch (e) {
      setMsg('Ошибка: ' + (e.response?.data || e.message));
    }
  };

  const pages = Math.ceil(total / PAGE_SIZE);

  return (
    <div>
      {msg && <div className={styles.msg}>{msg}</div>}
      <div className={styles.tableWrap}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th>ID</th><th>От кого</th><th>Мастеру</th><th>Оценка</th><th>Комментарий</th><th>Дата</th><th>Действия</th>
            </tr>
          </thead>
          <tbody>
            {loading ? (
              <tr><td colSpan={7} className={styles.tdCenter}>Загрузка...</td></tr>
            ) : items.length === 0 ? (
              <tr><td colSpan={7} className={styles.tdCenter}>Нет данных</td></tr>
            ) : items.map(r => (
              <tr key={r.id}>
                <td>{r.id}</td>
                <td><div>{r.fromUserName}</div><div className={styles.subText}>{r.fromUserEmail}</div></td>
                <td>{r.performerName}</td>
                <td>{'★'.repeat(r.rating)}{'☆'.repeat(5 - r.rating)}</td>
                <td className={styles.commentCell}>{r.comment || '—'}</td>
                <td>{new Date(r.createdAt).toLocaleDateString('ru-RU')}</td>
                <td>
                  <button className={styles.btnDanger} onClick={() => deleteReview(r.id)}>Удалить</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className={styles.pagination}>
        <span>Всего: {total}</span>
        <button className={styles.btn} disabled={page <= 1} onClick={() => setPage(p => p - 1)}>←</button>
        <span>{page} / {pages || 1}</span>
        <button className={styles.btn} disabled={page >= pages} onClick={() => setPage(p => p + 1)}>→</button>
      </div>
    </div>
  );
};

// ─────────────────────────────────────────────
// Главный компонент AdminPage
// ─────────────────────────────────────────────
const TABS = [
  { key: 'stats',       label: 'Статистика' },
  { key: 'users',       label: 'Пользователи' },
  { key: 'orders',      label: 'Заказы' },
  { key: 'performers',  label: 'Мастера' },
  { key: 'businesses',  label: 'Компании' },
  { key: 'services',    label: 'Услуги' },
  { key: 'reviews',     label: 'Отзывы' },
];

const AdminPage = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const [activeTab, setActiveTab] = useState('stats');

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const renderTab = () => {
    switch (activeTab) {
      case 'stats':      return <StatsTab />;
      case 'users':      return <UsersTab />;
      case 'orders':     return <OrdersTab />;
      case 'performers': return <PerformersTab />;
      case 'businesses': return <BusinessesTab />;
      case 'services':   return <ServicesTab />;
      case 'reviews':    return <ReviewsTab />;
      default:           return null;
    }
  };

  return (
    <div className={styles.page}>
      <div className={styles.topBar}>
        <span className={styles.title}>Панель администратора</span>
        <span className={styles.adminName}>{user?.name || user?.email}</span>
        <button className={styles.logoutBtn} onClick={handleLogout}>Выйти</button>
      </div>

      <div className={styles.tabs}>
        {TABS.map(t => (
          <button
            key={t.key}
            className={`${styles.tab} ${activeTab === t.key ? styles.tabActive : ''}`}
            onClick={() => setActiveTab(t.key)}
          >
            {t.label}
          </button>
        ))}
      </div>

      <div className={styles.content}>
        {renderTab()}
      </div>
    </div>
  );
};

export default AdminPage;
