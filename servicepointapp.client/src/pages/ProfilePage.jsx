import { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import Header from '../components/Header/Header';
import Sidebar from '../components/Sidebar/Sidebar';
import api from '../services/api';
import Card from '../components/UI/Card';
import Input from '../components/UI/Input';
import Button from '../components/UI/Button';
import styles from './ProfilePage.module.css';
import CreateBusinessModal from '../components/CreateBusinessModal/CreateBusinessModal';
import BusinessDashboard from '../components/BusinessDashboard/BusinessDashboard';
import BusinessCalendar from '../components/BusinessDashboard/BusinessCalendar';

const ProfilePage = () => {
  const { user, updateUser } = useAuth();
  const [searchParams] = useSearchParams();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [activeTab, setActiveTab] = useState('profile');

  const [editOpen, setEditOpen] = useState(false);
  const [performerOpen, setPerformerOpen] = useState(false);

  const [name, setName] = useState('');
  const [phone, setPhone] = useState('');
  const [city, setCity] = useState('');
  const [desc, setDesc] = useState('');
  const [portfolio, setPortfolio] = useState('');
  const [certs, setCerts] = useState('');
  const [loadingProfile, setLoadingProfile] = useState(false);
  const [profileMsg, setProfileMsg] = useState('');

  const [favorites, setFavorites] = useState([]);
  const [loadingFav, setLoadingFav] = useState(false);

  const [myServices, setMyServices] = useState([]);
  const [loadingServices, setLoadingServices] = useState(false);

  const [schedule, setSchedule] = useState([]);
  const [loadingSchedule, setLoadingSchedule] = useState(false);


  // Customer orders
  const [customerOrders, setCustomerOrders] = useState([]);
  const [customerHistory, setCustomerHistory] = useState([]);
  const [loadingOrders, setLoadingOrders] = useState(false);
  const [ordersTab, setOrdersTab] = useState('active'); // 'active' | 'history'
  const [cancellingId, setCancellingId] = useState(null);
  const [completingId, setCompletingId] = useState(null);
  const [rejectingId, setRejectingId] = useState(null);

  const [serviceSearch, setServiceSearch] = useState('');
  const [showCreateService, setShowCreateService] = useState(false);
  const [newService, setNewService] = useState({
    title: '', description: '', durationMinutes: 10, price: '', currency: 'RUB', categoryId: ''
  });

const [showEditService, setShowEditService] = useState(false);
const [editingServiceId, setEditingServiceId] = useState(null);
const [editServiceData, setEditServiceData] = useState({ title: '', description: '', durationMinutes: 10, price: '', currency: 'RUB', categoryId: '' });

  const [categories, setCategories] = useState([]);
  const [serviceCreateMsg, setServiceCreateMsg] = useState('');
  const [serviceCreateLoading, setServiceCreateLoading] = useState(false);
  const [confirmDelete, setConfirmDelete] = useState({ open: false, serviceId: null, title: '' });


  const [categorySearch, setCategorySearch] = useState('');
  const [showCategoryDropdown, setShowCategoryDropdown] = useState(false);
  const [filteredCategories, setFilteredCategories] = useState([]);

  const [showReviewsModal, setShowReviewsModal] = useState(false);
  const [selectedServiceForReviews, setSelectedServiceForReviews] = useState(null);

  const [favoriteIds, setFavoriteIds] = useState(new Set());

  const [reviewsModal, setReviewsModal] = useState({ open: false, performerId: null });
  const [reviews, setReviews] = useState([]);
  const [loadingReviews, setLoadingReviews] = useState(false);
  const [replyingToId, setReplyingToId] = useState(null);
  const [replyText, setReplyText] = useState('');
  const [replyLoading, setReplyLoading] = useState(false);

  // Работа с графиком
  const [showScheduleModal, setShowScheduleModal] = useState(false);
  const [editingDay, setEditingDay] = useState(null); // { dayOfWeek: 0..6, start: '09:00', end: '18:00' }
  const [tempStartStr, setTempStartStr] = useState('09:00');
  const [tempEndStr, setTempEndStr] = useState('18:00');

  const [showCreateBusiness, setShowCreateBusiness] = useState(false);
  const [dashboardKey, setDashboardKey] = useState(0);

  // My written reviews tab
  const [myReviews, setMyReviews] = useState([]);
  const [loadingMyReviews, setLoadingMyReviews] = useState(false);

  // Review modal state
  const [reviewModal, setReviewModal_new] = useState({ open: false, order: null });
  const [reviewRating, setReviewRating] = useState(0);
  const [reviewComment, setReviewComment] = useState('');
  const [reviewHover, setReviewHover] = useState(0);
  const [reviewLoading, setReviewLoading] = useState(false);
  const [reviewMsg, setReviewMsg] = useState('');

  // Смена режима работы
  const [showWorkModeModal, setShowWorkModeModal] = useState(false);
  const [workModePassword, setWorkModePassword] = useState('');
  const [workModeLoading, setWorkModeLoading] = useState(false);
  const [workModeMsg, setWorkModeMsg] = useState('');
  const [pendingModePassword, setPendingModePassword] = useState(null); // null = обычный поток; string = режим смены работы




  const roundUpToNearest10 = (timeStr) => {
  if (!timeStr || !/^\d{1,2}:\d{2}$/.test(timeStr)) return timeStr;
  const [h, m] = timeStr.split(':').map(Number);
  if (m % 10 === 0) return timeStr;
  const totalMinutes = h * 60 + m;
  const rounded = Math.ceil(totalMinutes / 10) * 10;
  const newH = Math.floor(rounded / 60) % 24;
  const newM = rounded % 60;

  return `${String(newH).padStart(2, '0')}:${String(newM).padStart(2, '0')}`;
  };
  
  useEffect(() => {
    api.get('/categories')
      .then(res => setCategories(res.data))
      .catch(() => {});
  }, []);

  useEffect(() => {
    const openParam = searchParams.get('open');
    if (openParam === 'becomePerformer' && !user?.performerId) {
      setPerformerOpen(true);
    }
    const tabParam = searchParams.get('tab');
    const validTabs = ['profile', 'favorites', 'orders', 'myreviews', 'services', 'work', 'business', 'schedule'];
    if (tabParam && validTabs.includes(tabParam)) {
      setActiveTab(tabParam);
    }
  }, [searchParams, user]);

  useEffect(() => {
    if (user) {
      setName(user.name || '');
      setPhone(user.phoneNumber || '');
      setCity(user.city || '');
      setDesc(user.description || '');
      setPortfolio(user.portfolioUrl || '');
      setCerts(user.certificates || '');
    }
  }, [user]);

  useEffect(() => {
    if (activeTab === 'favorites') {
      setLoadingFav(true);
      api.get('/favorites').then(res => setFavorites(res.data)).catch(()=>{}).finally(()=>setLoadingFav(false));
    }
    if (activeTab === 'services') {
      setLoadingServices(true);
      Promise.all([
        api.get('/services/MyServices'),
        api.get('/favorites')
      ])
        .then(([servicesRes, favRes]) => {
          setMyServices(servicesRes.data);
          const favSet = new Set(favRes.data.map(f => f.serviceId));
          setFavoriteIds(favSet);
        })
        .catch(() => {})
        .finally(() => setLoadingServices(false));
    }
    if (activeTab === 'schedule') {
      setLoadingSchedule(true);
      api.get('/schedule').then(res => setSchedule(res.data)).catch(()=>{}).finally(()=>setLoadingSchedule(false));
    }
    {activeTab === 'business' && (
      <BusinessDashboard
        key={dashboardKey}
        onCreateBusiness={() => setShowCreateBusiness(true)}
      />
    )}
    if (activeTab === 'orders') {
      setLoadingOrders(true);
      Promise.all([
        api.get('/orders/my'),
        api.get('/orders/history/customer'),
      ]).then(([activeRes, histRes]) => {
        setCustomerOrders(activeRes.data);
        // history endpoint returns all; filter to completed/cancelled
        setCustomerHistory(histRes.data.filter(o => o.status === 'Completed' || o.status === 'Cancelled'));
      }).catch(() => {}).finally(() => setLoadingOrders(false));
    }
    if (activeTab === 'myreviews') {
      setLoadingMyReviews(true);
      api.get('/review/MyReviews')
        .then(res => setMyReviews(res.data))
        .catch(() => {})
        .finally(() => setLoadingMyReviews(false));
    }
  }, [activeTab]);

  const refreshOrders = () => {
    Promise.all([
      api.get('/orders/my'),
      api.get('/orders/history/customer'),
    ]).then(([activeRes, histRes]) => {
      setCustomerOrders(activeRes.data);
      setCustomerHistory(histRes.data.filter(o => o.status === 'Completed' || o.status === 'Cancelled'));
    }).catch(() => {});
  };

  useEffect(() => {
    if (activeTab !== 'orders') return;
    const interval = setInterval(refreshOrders, 30000);
    return () => clearInterval(interval);
  }, [activeTab]);

  const submitProfile = async (e, onSuccess) => {
    e.preventDefault();
    setLoadingProfile(true);
    setProfileMsg('');
    try {
      await api.patch('/Profile/UpdateProfile', { name, phoneNumber: phone, city, description: desc || null, portfolioUrl: portfolio || null, certificates: certs || null });
      await updateUser();
      setProfileMsg('Профиль обновлён');
      if (onSuccess) onSuccess();
    } catch (err) {
      setProfileMsg(err.response?.data?.message || 'Ошибка обновления');
    } finally {
      setLoadingProfile(false);
    }
  };

  const handleUpdateProfile = (e) => submitProfile(e, () => setEditOpen(false));

  const handleBecomePerformer = async (e) => {
    e.preventDefault();
    if (!phone.trim() || !city.trim()) { setProfileMsg('Телефон и город обязательны'); return; }
    setLoadingProfile(true);
    setProfileMsg('');
    try {
      await api.post('/Profile/BecomePerformer', { description: desc || '', portfolioUrl: portfolio || '', certificates: certs || '' });
      await api.patch('/Profile/UpdateProfile', { name, phoneNumber: phone, city, description: desc || null, portfolioUrl: portfolio || null, certificates: certs || null });
      await updateUser();
      setPerformerOpen(false);
    } catch (err) {
      setProfileMsg(err.response?.data?.message || 'Ошибка');
    } finally {
      setLoadingProfile(false);
    }
  };

  const handleCancelOrder = async (orderId) => {
    setCancellingId(orderId);
    try {
      await api.put(`/orders/${orderId}/cancel`);
      setCustomerOrders(prev => prev.filter(o => o.id !== orderId));
      api.get('/orders/history/customer').then(r => {
        setCustomerHistory(r.data.filter(o => o.status === 'Completed' || o.status === 'Cancelled'));
      }).catch(() => {});
    } catch { /* ignore */ }
    finally { setCancellingId(null); }
  };

  const handleCompleteOrder = async (orderId) => {
    setCompletingId(orderId);
    try {
      await api.put(`/orders/${orderId}/complete`);
      setCustomerOrders(prev => prev.filter(o => o.id !== orderId));
      api.get('/orders/history/customer').then(r => {
        setCustomerHistory(r.data.filter(o => o.status === 'Completed' || o.status === 'Cancelled'));
      }).catch(() => {});
    } catch { /* ignore */ }
    finally { setCompletingId(null); }
  };

  const handleRejectCompletion = async (orderId) => {
    setRejectingId(orderId);
    try {
      await api.put(`/orders/${orderId}/reject-completion`);
      refreshOrders();
    } catch { /* ignore */ }
    finally { setRejectingId(null); }
  };

  const handleRemoveFavorite = async (serviceId) => {
    try {
      await api.delete(`/favorites/${serviceId}`);
      setFavorites(prev => prev.filter(f => f.serviceId !== serviceId));
    } catch {
      // ignore network errors for favorites
    }
  };

  const tabs = [
    { key: 'profile', label: 'Профиль' },
    { key: 'favorites', label: 'Избранное' },
    { key: 'orders', label: 'Мои заказы' },
    { key: 'myreviews', label: 'Мои отзывы' },
  ];
  if (user?.performerId) {
    tabs.push({ key: 'services', label: 'Мои услуги' });
    tabs.push({ key: 'schedule', label: 'График работы' });
    if (user.isRemoteWorker) {
      tabs.push({ key: 'work', label: 'Работа' });
    } else {
      tabs.push({ key: 'business', label: 'Компания' });
    }
  }

  // Если активная вкладка пропала из-за смены режима — переключить на профиль
  useEffect(() => {
    if (!user?.performerId) return;
    const validKeys = tabs.map(t => t.key);
    if (!validKeys.includes(activeTab)) {
      setActiveTab(user.isRemoteWorker ? 'work' : 'business');
    }
  }, [user?.isRemoteWorker]);

  return (
    <div className={styles.page}>
      <Header onMenuToggle={() => setSidebarOpen(!sidebarOpen)} />
      <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />
      <main className={styles.main}>
        <div className={activeTab === 'business' ? styles.containerWide : styles.container}>
          <div className={styles.tabs}>
            {tabs.map(tab => (
              <button key={tab.key} className={`${styles.tab} ${activeTab === tab.key ? styles.active : ''}`} onClick={() => setActiveTab(tab.key)}>
                {tab.label}
              </button>
            ))}
          </div>

          <div className={styles.content}>
            {activeTab === 'profile' && (
              <Card className={styles.profileCard}>
                <div className={styles.avatarBlock}>
                  <div className={styles.avatar}>{user?.name ? user.name.charAt(0).toUpperCase() : '?'}</div>
                  <h2 className={styles.fullName}>{user?.name || 'Неизвестно'}</h2>
                </div>
                <div className={styles.infoList}>
                  <div className={styles.infoRow}><span className={styles.infoLabel}>Email</span><span className={styles.infoValue}>{user?.email}</span></div>
                  <div className={styles.infoRow}><span className={styles.infoLabel}>Телефон</span><span className={styles.infoValue}>{user?.phoneNumber || '—'}</span></div>
                  <div className={styles.infoRow}><span className={styles.infoLabel}>Город</span><span className={styles.infoValue}>{user?.city || '—'}</span></div>
                  {user?.performerId && (
                    <>
                      <div className={styles.infoRow}><span className={styles.infoLabel}>Рейтинг</span><span className={styles.infoValue}>{user.rating} / 5</span></div>
                      <div className={styles.infoRow}><span className={styles.infoLabel}>Выполнено заказов</span><span className={styles.infoValue}>{user.completedOrdersCount}</span></div>
                      <div className={styles.infoRow}><span className={styles.infoLabel}>Описание</span><span className={styles.infoValue}>{user.description || '—'}</span></div>
                      <div className={styles.infoRow}><span className={styles.infoLabel}>Портфолио</span><span className={styles.infoValue}>{user.portfolioUrl ? <a href={user.portfolioUrl} target="_blank" rel="noreferrer">Открыть</a> : '—'}</span></div>
                      <div className={styles.infoRow}><span className={styles.infoLabel}>Сертификаты</span><span className={styles.infoValue}>{user.certificates || '—'}</span></div>
                      <div className={styles.infoRow}><span className={styles.infoLabel}>Режим работы</span><span className={styles.infoValue}>{user.isRemoteWorker ? 'Выездной' : 'Стационарный'}</span></div>
                    </>
                  )}
                </div>
                <div className={styles.actionButtons}>
                  <Button onClick={() => setEditOpen(true)}>Редактировать</Button>
                  {!user?.performerId && <Button onClick={() => setPerformerOpen(true)} variant="secondary">Стать мастером</Button>}
                  {user?.performerId && (
                    <Button variant="secondary" onClick={() => { setWorkModeMsg(''); setWorkModePassword(''); setShowWorkModeModal(true); }}>
                      Сменить режим работы
                    </Button>
                  )}
                </div>
              </Card>
            )}

            {activeTab === 'favorites' && (
              <Card className={styles.servicesCard}>
                <h2 className={styles.title}>Избранное</h2>
                {loadingFav ? (
                  <p style={{ textAlign: 'center', color: '#9B8E87' }}>Загрузка...</p>
                ) : favorites.length === 0 ? (
                  <div className={styles.emptyServices}>
                    <p>В избранном пока ничего нет</p>
                  </div>
                ) : (
                  <div className={styles.favList}>
                    {favorites.map(fav => (
                      <div key={fav.serviceId} className={styles.favCard}>
                        <div className={styles.favMain}>
                          <div className={styles.favTop}>
                            <span className={styles.favTitle}>{fav.title}</span>
                            <span className={styles.favPrice}>{fav.price.toLocaleString('ru-RU')} {fav.currency}</span>
                          </div>
                          {fav.description && (
                            <p className={styles.favDesc}>{fav.description}</p>
                          )}
                          <div className={styles.favMeta}>
                            <span className={styles.favPerformer}>
                              <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" style={{ verticalAlign: 'middle', marginRight: 4 }}>
                                <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/>
                              </svg>
                              {fav.performerName}
                            </span>
                            <span className={styles.favDur}>
                              <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" style={{ verticalAlign: 'middle', marginRight: 4 }}>
                                <circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>
                              </svg>
                              {fav.durationMinutes} мин
                            </span>
                            {fav.isRemote && (
                              <span className={styles.favRemote}>Выездной</span>
                            )}
                            {fav.performerRatingCount > 0 && (
                              <span className={styles.favRating}>
                                ★ {fav.performerRating.toFixed(1)}
                                <span className={styles.favRatingCount}> ({fav.performerRatingCount})</span>
                              </span>
                            )}
                          </div>
                        </div>
                        <button
                          className={styles.favRemoveBtn}
                          onClick={() => handleRemoveFavorite(fav.serviceId)}
                          title="Убрать из избранного"
                        >
                          ♥
                        </button>
                      </div>
                    ))}
                  </div>
                )}
              </Card>
            )}

            {activeTab === 'orders' && (
              <Card className={styles.servicesCard}>
                <h2 className={styles.title}>Мои заказы</h2>
                <div className={styles.tabs} style={{ marginBottom: 16 }}>
                  <button
                    className={`${styles.tab} ${ordersTab === 'active' ? styles.active : ''}`}
                    onClick={() => setOrdersTab('active')}
                  >
                    Активные
                  </button>
                  <button
                    className={`${styles.tab} ${ordersTab === 'history' ? styles.active : ''}`}
                    onClick={() => setOrdersTab('history')}
                  >
                    История
                  </button>
                </div>
                {loadingOrders ? (
                  <p style={{ textAlign: 'center', color: '#9B8E87' }}>Загрузка...</p>
                ) : ordersTab === 'active' ? (
                  customerOrders.length === 0 ? (
                    <div className={styles.emptyServices}>
                      <p>Активных заказов нет</p>
                    </div>
                  ) : (
                    <div className={styles.orderList}>
                      {customerOrders.map(order => (
                        <div key={order.id} className={styles.orderCard}>
                          <div className={styles.orderTop}>
                            <div>
                              <div className={styles.orderServices}>
                                {order.services?.map(s => s.title).join(', ') || '—'}
                              </div>
                              <div className={styles.orderPerformer}>Мастер: {order.performerName}</div>
                            </div>
                            <span className={`${styles.orderStatus} ${styles[`status_${order.status}`]}`}>
                              {order.status === 'Created' ? 'Ожидает' : order.status === 'InProgress' ? 'В процессе' : order.status === 'PendingCompletion' ? 'Ожидает подтверждения' : order.status}
                            </span>
                          </div>
                          <div className={styles.orderMeta}>
                            <span>📅 {new Date(order.startTime).toLocaleDateString('ru-RU', { day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' })}</span>
                            <span>🕐 {new Date(order.startTime).toLocaleTimeString('ru-RU', { hour: '2-digit', minute: '2-digit', timeZone: 'UTC' })}</span>
                            <span>⏱ {order.totalDurationMinutes} мин</span>
                            <span>💰 {Number(order.totalPrice).toLocaleString('ru-RU')} {order.services?.[0] ? '' : 'PLN'}</span>
                          </div>
                          {order.addressText && (
                            <div className={styles.orderAddress}>📍 {order.addressText}</div>
                          )}
                          {order.status === 'Created' && (
                            <div className={styles.orderActions}>
                              <Button
                                variant="secondary"
                                disabled={cancellingId === order.id}
                                onClick={() => handleCancelOrder(order.id)}
                              >
                                {cancellingId === order.id ? 'Отмена...' : 'Отменить'}
                              </Button>
                            </div>
                          )}
                          {order.status === 'PendingCompletion' && (
                            <div className={styles.orderActions}>
                              <Button
                                disabled={completingId === order.id}
                                onClick={() => handleCompleteOrder(order.id)}
                              >
                                {completingId === order.id ? 'Подтверждаем...' : 'Подтвердить'}
                              </Button>
                              <Button
                                variant="secondary"
                                disabled={rejectingId === order.id}
                                onClick={() => handleRejectCompletion(order.id)}
                              >
                                {rejectingId === order.id ? 'Отклоняем...' : 'Не подтверждать'}
                              </Button>
                            </div>
                          )}
                        </div>
                      ))}
                    </div>
                  )
                ) : (
                  customerHistory.length === 0 ? (
                    <div className={styles.emptyServices}>
                      <p>История заказов пуста</p>
                    </div>
                  ) : (
                    <div className={styles.orderList}>
                      {customerHistory.map(order => (
                        <div key={order.id} className={styles.orderCard}>
                          <div className={styles.orderTop}>
                            <div>
                              <div className={styles.orderServices}>
                                {order.services?.map(s => s.title).join(', ') || '—'}
                              </div>
                              <div className={styles.orderPerformer}>Мастер: {order.performerName}</div>
                            </div>
                            <span className={`${styles.orderStatus} ${styles[`status_${order.status}`]}`}>
                              {order.status === 'Completed' ? 'Завершён' : order.status === 'Cancelled' ? 'Отменён' : order.status}
                            </span>
                          </div>
                          <div className={styles.orderMeta}>
                            <span>📅 {new Date(order.startTime).toLocaleDateString('ru-RU', { day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' })}</span>
                            <span>🕐 {new Date(order.startTime).toLocaleTimeString('ru-RU', { hour: '2-digit', minute: '2-digit', timeZone: 'UTC' })}</span>
                            <span>⏱ {order.totalDurationMinutes} мин</span>
                            <span>💰 {Number(order.totalPrice).toLocaleString('ru-RU')}</span>
                          </div>
                          {order.addressText && (
                            <div className={styles.orderAddress}>📍 {order.addressText}</div>
                          )}
                          {order.cancellationReason && (
                            <div className={styles.orderCancelReason}>
                              Причина отмены: {order.cancellationReason}
                            </div>
                          )}
                          {order.status === 'Completed' && (
                            <div className={styles.orderActions}>
                              <Button variant="secondary" onClick={() => {
                                setReviewModal_new({ open: true, order });
                                setReviewRating(0);
                                setReviewComment('');
                                setReviewMsg('');
                              }}>
                                Оставить отзыв
                              </Button>
                            </div>
                          )}
                        </div>
                      ))}
                    </div>
                  )
                )}
              </Card>
            )}

            {activeTab === 'myreviews' && (
              <Card className={styles.servicesCard}>
                <h2 className={styles.title}>Мои отзывы</h2>
                {loadingMyReviews ? (
                  <p style={{ textAlign: 'center', color: '#9B8E87' }}>Загрузка...</p>
                ) : myReviews.length === 0 ? (
                  <div className={styles.emptyServices}>
                    <p>Вы ещё не оставили ни одного отзыва</p>
                  </div>
                ) : (
                  <ul className={styles.reviewsList}>
                    {myReviews.map(r => (
                      <li key={r.id} className={styles.reviewItem}>
                        <div className={styles.reviewHeader}>
                          <span className={styles.reviewUser}>
                            {r.serviceTitle
                              ? `${r.serviceTitle}${r.toPerformerName ? ` · ${r.toPerformerName}` : ''}`
                              : (r.toPerformerName || `Мастер #${r.toPerformerId}`)}
                          </span>
                          <span className={styles.reviewRating}>
                            {[1, 2, 3, 4, 5].map(star => (
                              <span key={star} className={star <= r.rating ? styles.starFilled : styles.starEmpty}>★</span>
                            ))}
                          </span>
                        </div>
                        {r.comment && <p className={styles.reviewComment}>{r.comment}</p>}
                        <span className={styles.reviewDate}>{new Date(r.createdAt).toLocaleDateString('ru-RU')}</span>
                        {r.replyText && (
                          <div className={styles.replyBlock}>
                            <span className={styles.replyLabel}>Ответ мастера:</span>
                            <p className={styles.replyText}>{r.replyText}</p>
                            {r.replyDate && (
                              <span className={styles.reviewDate}>{new Date(r.replyDate).toLocaleDateString('ru-RU')}</span>
                            )}
                          </div>
                        )}
                      </li>
                    ))}
                  </ul>
                )}
              </Card>
            )}

            {activeTab === 'services' && (
              <Card className={styles.servicesCard}>
                <div className={styles.titleRow}>
                  <h2 className={styles.title}>Мои услуги</h2>
                  <button
                    className={styles.addServiceButton}
                    onClick={() => setShowCreateService(true)}
                    title="Создать услугу"
                  >
                    +
                  </button>
                </div>
                <div className={styles.serviceControls}>
                  <div className={styles.searchContainer}>
                    <input
                      type="text"
                      placeholder="Поиск услуг..."
                      value={serviceSearch}
                      onChange={(e) => setServiceSearch(e.target.value)}
                      className={styles.searchInput}
                    />
                    <button className={styles.searchSubmit} type="button" aria-label="Поиск">
                      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                        <circle cx="11" cy="11" r="8"/>
                        <path d="M21 21l-4.35-4.35"/>
                      </svg>
                    </button>
                  </div>
                </div>
                {loadingServices ? (
                  <p>Загрузка...</p>
                ) : myServices.length === 0 ? (
                  <div className={styles.emptyServices}>
                    <p>У вас пока нет услуг</p>
                  </div>
                ) : (
                  <div className={styles.serviceGrid}>
                    {myServices
                      .filter(s =>
                        serviceSearch === '' ||
                        s.title.toLowerCase().includes(serviceSearch.toLowerCase()) ||
                        (s.description && s.description.toLowerCase().includes(serviceSearch.toLowerCase()))
                      )
                      .map(service => (
                        <div key={service.id} className={styles.serviceCard}>
                          <div className={styles.serviceTop}>
                            <div className={styles.serviceHeader}>
                              <div className={styles.titleWithHeart}>
                                <button
                                  className={`${styles.heartButton} ${favoriteIds.has(service.id) ? styles.heartFilled : ''}`}
                                  onClick={async () => {
                                    try {
                                      if (favoriteIds.has(service.id)) {
                                        await api.delete(`/favorites/${service.id}`);
                                        setFavoriteIds(prev => {
                                          const next = new Set(prev);
                                          next.delete(service.id);
                                          return next;
                                        });
                                      } else {
                                        await api.post(`/favorites/${service.id}`);
                                        setFavoriteIds(prev => new Set(prev).add(service.id));
                                      }
                                    } catch {
                                      alert('Не удалось обновить избранное');
                                    }
                                  }}
                                >
                                  ♥
                                </button>
                                <h3 className={styles.serviceTitle}>{service.title}</h3>
                              </div>
                              <span className={styles.servicePrice}>{service.price} {service.currency}</span>
                            </div>
                            <p className={styles.serviceDesc}>{service.description || 'Без описания'}</p>
                            <div className={styles.serviceMeta}>
                              <button
                                className={styles.ratingButton}
                                onClick={async () => {
                                  setSelectedServiceForReviews({ id: service.id, title: service.title });
                                  setShowReviewsModal(true);
                                  setLoadingReviews(true);
                                  try {
                                    const res = await api.get(`/reviews/service/${service.id}`);
                                    setReviews(res.data);
                                  } catch {
                                    setReviews([]);
                                  } finally {
                                    setLoadingReviews(false);
                                  }
                                }}
                              >
                                <div className={styles.ratingBlock}>
                                  {[1,2,3,4,5].map(star => (
                                    <span key={star} className={star <= Math.round(user?.rating || 0) ? styles.starFilled : styles.starEmpty}>★</span>
                                  ))}
                                  <span className={styles.ratingValue}>{user?.rating?.toFixed(1) || '0.0'}</span>
                                </div>
                              </button>
                              <span className={styles.orderCount}>Выполнено: {user?.completedOrdersCount || 0}</span>
                            </div>
                            <div className={styles.serviceActions}>
                              <Button variant="secondary" onClick={() => {
                                // Открываем модальное окно редактирования с заполненными данными
                                setEditingServiceId(service.id);
                                setEditServiceData({
                                  title: service.title,
                                  description: service.description || '',
                                  durationMinutes: service.durationMinutes,
                                  price: service.price.toString(),
                                  currency: service.currency,
                                  categoryId: service.categoryId?.toString() || ''
                                });
                                // Предзаполняем поиск категории, если категория была выбрана
                                setCategorySearch(categories.find(c => c.id === service.categoryId)?.name || '');
                                setShowEditService(true);
                              }}>✎</Button>

                             <Button variant="secondary" onClick={() => {
                                setConfirmDelete({ open: true, serviceId: service.id, title: service.title });
                              }}>✕</Button>
                            </div>
                            <div className={styles.serviceFooter}>
                              <Button
                                variant="secondary"
                                onClick={() => window.location.href = `/performer/${service.performerId}`}
                              >
                                Профиль мастера
                              </Button>
                            </div>
                          </div>
                        </div>
                      ))}
                  </div>
                )}
              </Card>
            )}

            {activeTab === 'schedule' && (
              <Card className={styles.servicesCard}>
                <h2 className={styles.title}>График работы</h2>
                {loadingSchedule ? (
                  <p>Загрузка...</p>
                ) : (
                  <div className={styles.scheduleGrid}>
                    {/* Отображаем все дни недели */}
                    {['Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб', 'Вс'].map((dayName, idx) => {
                      // Frontend 0=Пн..6=Вс, C# DayOfWeek 0=Вс..6=Сб → (idx+1)%7
                      const daySchedule = schedule.find(s => s.dayOfWeek === (idx + 1) % 7);
                      return (
                        <div key={idx} className={styles.scheduleCard}>
                          <div className={styles.scheduleDayName}>{dayName}</div>
                          {daySchedule ? (
                            <div className={styles.scheduleTime}>
                              {daySchedule.startTime?.substring(0, 5)} – {daySchedule.endTime?.substring(0, 5)}
                            </div>
                          ) : (
                            <div className={styles.scheduleTime}>Выходной</div>
                          )}
                          <div><Button
                            variant="secondary"
                            onClick={() => {
                              if (daySchedule) {
                                setTempStartStr(daySchedule.startTime.substring(0, 5));
                                setTempEndStr(daySchedule.endTime.substring(0, 5));
                              } else {
                                setTempStartStr('09:00');
                                setTempEndStr('18:00');
                              }
                              setEditingDay(idx);
                              setShowScheduleModal(true);
                            }}
                          >
                            Редактировать
                          </Button>
                          </div>
                        </div>
                      );
                    })}
                  </div>
                )}
              </Card>
            )}

            {activeTab === 'business' && (
  <BusinessDashboard
    key={dashboardKey}
    onCreateBusiness={() => setShowCreateBusiness(true)}
  />
)}

            

            {activeTab === 'work' && (
              <div>
                <BusinessCalendar />
              </div>
            )}
          </div>
        </div>

        {editOpen && (
          <div className={styles.modalOverlay} onClick={() => setEditOpen(false)}>
            <div className={styles.modal} onClick={e => e.stopPropagation()}>
              <h2 className={styles.title}>Редактировать профиль</h2>
              {profileMsg && <div className={styles.message}>{profileMsg}</div>}
              <form onSubmit={handleUpdateProfile}>
                <Input label="Имя" id="editName" value={name} onChange={e => setName(e.target.value)} />
                <Input label="Телефон" id="editPhone" value={phone} onChange={e => setPhone(e.target.value)} />
                <Input label="Город" id="editCity" value={city} onChange={e => setCity(e.target.value)} />
                {user?.performerId && (
                  <>
                    <Input label="Описание" id="editDesc" value={desc} onChange={e => setDesc(e.target.value)} />
                    <Input label="Портфолио (URL)" id="editPortfolio" value={portfolio} onChange={e => setPortfolio(e.target.value)} />
                    <Input label="Сертификаты" id="editCerts" value={certs} onChange={e => setCerts(e.target.value)} />
                  </>
                )}
                <div className={styles.buttonContainer}>
                  <Button type="submit" disabled={loadingProfile}>{loadingProfile ? 'Сохранение...' : 'Сохранить'}</Button>
                  <Button variant="secondary" onClick={() => setEditOpen(false)} type="button">Отмена</Button>
                </div>
              </form>
            </div>
          </div>
        )}

        {performerOpen && (
          <div className={styles.modalOverlay} onClick={() => setPerformerOpen(false)}>
            <div className={styles.modal} onClick={e => e.stopPropagation()}>
              <h2 className={styles.title}>Стать мастером</h2>
              <p className={styles.subtitle}>Заполните информацию о себе</p>
              {profileMsg && <div className={styles.message}>{profileMsg}</div>}
              <form onSubmit={handleBecomePerformer}>
                <Input label="Имя" id="becName" value={name} onChange={e => setName(e.target.value)} required />
                <Input label="Телефон" id="becPhone" value={phone} onChange={e => setPhone(e.target.value)} required />
                <Input label="Город" id="becCity" value={city} onChange={e => setCity(e.target.value)} required />
                <Input label="Описание" id="becDesc" value={desc} onChange={e => setDesc(e.target.value)} />
                <Input label="Портфолио (URL)" id="becPortfolio" value={portfolio} onChange={e => setPortfolio(e.target.value)} />
                <Input label="Сертификаты" id="becCerts" value={certs} onChange={e => setCerts(e.target.value)} />
                <div className={styles.buttonContainer}>
                  <Button type="submit" disabled={loadingProfile}>{loadingProfile ? 'Сохранение...' : 'Сохранить и стать мастером'}</Button>
                  <Button variant="secondary" onClick={() => setPerformerOpen(false)} type="button">Отмена</Button>
                </div>
              </form>
            </div>
          </div>
        )}

        {showCreateService && (
          <div className={styles.modalOverlay} onClick={() => setShowCreateService(false)}>
            <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
              <h2 className={styles.title}>Новая услуга</h2>
              {serviceCreateMsg && <div className={styles.message}>{serviceCreateMsg}</div>}
              <form onSubmit={async (e) => {
                e.preventDefault();
                setServiceCreateLoading(true);
                setServiceCreateMsg('');
                try {
                  await api.post('/services/Create', {
                    title: newService.title,
                    description: newService.description || null,
                    durationMinutes: newService.durationMinutes,
                    price: parseFloat(newService.price) || 0,
                    currency: newService.currency,
                    categoryId: newService.categoryId ? parseInt(newService.categoryId) : null
                  });
                  setShowCreateService(false);
                  const res = await api.get('/services/MyServices');
                  setMyServices(res.data);
                } catch (err) {
                  setServiceCreateMsg(err.response?.data?.message || 'Ошибка создания');
                } finally {
                  setServiceCreateLoading(false);
                }
              }}>
                <Input label="Название" value={newService.title} onChange={e => setNewService({...newService, title: e.target.value})} required />
                <Input label="Описание" value={newService.description} onChange={e => setNewService({...newService, description: e.target.value})} />
                <Input label="Длительность (мин)" type="number" value={newService.durationMinutes} onChange={e => setNewService({...newService, durationMinutes: parseInt(e.target.value)})} required min={10} />
                <Input label="Цена" type="number" placeholder="0" value={newService.price}  onChange={e => setNewService({...newService, price: e.target.value})}  required min="0" step="any" />
                <Input label="Валюта" value={newService.currency} onChange={e => setNewService({...newService, currency: e.target.value})} required />
                <div className={styles.field}>
                  <label className={styles.label}>Категория</label>
                  <div className={styles.autocompleteWrapper}>
                    <input
                      type="text"
                      placeholder="Введите категорию..."
                      value={categorySearch}
                      onChange={(e) => {
                        const val = e.target.value;
                        setCategorySearch(val);
                        setFilteredCategories(
                          categories.filter(cat => cat.name.toLowerCase().includes(val.toLowerCase()))
                        );
                        setShowCategoryDropdown(true);
                        setNewService({...newService, categoryId: ''});
                      }}
                      onFocus={() => {
                        setFilteredCategories(categories);
                        setShowCategoryDropdown(true);
                      }}
                      onBlur={() => setTimeout(() => setShowCategoryDropdown(false), 150)}
                      className={styles.categoryInput}
                    />
                    {showCategoryDropdown && filteredCategories.length > 0 && (
                      <ul className={styles.dropdownList}>
                        {filteredCategories.map(cat => (
                          <li
                            key={cat.id}
                            onMouseDown={() => {
                              setCategorySearch(cat.name);
                              setNewService({...newService, categoryId: cat.id.toString()});
                              setShowCategoryDropdown(false);
                            }}
                            className={styles.dropdownItem}
                          >
                            {cat.name}
                          </li>
                        ))}
                      </ul>
                    )}
                  </div>
                </div>
                <div className={styles.buttonContainer}>
                  <Button type="submit" disabled={serviceCreateLoading}>{serviceCreateLoading ? 'Создание...' : 'Создать'}</Button>
                  <Button variant="secondary" onClick={() => setShowCreateService(false)} type="button">Отмена</Button>
                </div>
              </form>
            </div>
          </div>
        )}

        {/* ===== Модальное окно отзывов об услуге ===== */}
          {showReviewsModal && (
            <div className={styles.modalOverlay} onClick={() => { setShowReviewsModal(false); setReplyingToId(null); setReplyText(''); }}>
              <div className={styles.serviceReviewsModal} onClick={e => e.stopPropagation()}>
                <div className={styles.serviceReviewsHeader}>
                  <h2 className={styles.title} style={{ marginBottom: 0 }}>Отзывы: {selectedServiceForReviews?.title}</h2>
                  <button className={styles.modalCloseBtn} onClick={() => { setShowReviewsModal(false); setReplyingToId(null); setReplyText(''); }}>✕</button>
                </div>
                {loadingReviews ? (
                  <p style={{ textAlign: 'center', color: '#9B8E87', padding: '24px 0' }}>Загрузка...</p>
                ) : reviews.length === 0 ? (
                  <p style={{ textAlign: 'center', color: '#9B8E87', padding: '24px 0' }}>Отзывов на эту услугу пока нет</p>
                ) : (
                  <ul className={styles.reviewsList}>
                    {reviews.map(r => (
                      <li key={r.id} className={styles.reviewItem}>
                        <div className={styles.reviewHeader}>
                          <span className={styles.reviewUser}>{r.fromUserName}</span>
                          <span className={styles.reviewRating}>
                            {[1,2,3,4,5].map(star => (
                              <span key={star} className={star <= r.rating ? styles.starFilled : styles.starEmpty}>★</span>
                            ))}
                          </span>
                        </div>
                        {r.comment && <p className={styles.reviewComment}>{r.comment}</p>}
                        <span className={styles.reviewDate}>{new Date(r.createdAt).toLocaleDateString('ru-RU')}</span>

                        {/* Уже есть ответ */}
                        {r.replyText && (
                          <div className={styles.replyBlock}>
                            <span className={styles.replyLabel}>Ответ мастера:</span>
                            <p className={styles.replyText}>{r.replyText}</p>
                            <span className={styles.reviewDate}>{r.replyDate ? new Date(r.replyDate).toLocaleDateString('ru-RU') : ''}</span>
                          </div>
                        )}

                        {/* Форма ответа */}
                        {!r.replyText && (
                          replyingToId === r.id ? (
                            <div className={styles.replyForm}>
                              <textarea
                                className={styles.replyInput}
                                placeholder="Напишите ответ..."
                                value={replyText}
                                onChange={e => setReplyText(e.target.value)}
                                rows={3}
                              />
                              <div style={{ display: 'flex', gap: 8, marginTop: 8 }}>
                                <Button
                                  variant="primary"
                                  disabled={replyLoading || !replyText.trim()}
                                  onClick={async () => {
                                    setReplyLoading(true);
                                    try {
                                      await api.post('/reviews/reply', { reviewId: r.id, replyText });
                                      const res = await api.get(`/reviews/service/${selectedServiceForReviews.id}`);
                                      setReviews(res.data);
                                      setReplyingToId(null);
                                      setReplyText('');
                                    } catch { /* ignore */ }
                                    finally { setReplyLoading(false); }
                                  }}
                                >
                                  {replyLoading ? 'Отправка...' : 'Отправить'}
                                </Button>
                                <Button variant="secondary" onClick={() => { setReplyingToId(null); setReplyText(''); }}>Отмена</Button>
                              </div>
                            </div>
                          ) : (
                            <button className={styles.replyButton} onClick={() => { setReplyingToId(r.id); setReplyText(''); }}>
                              Ответить
                            </button>
                          )
                        )}
                      </li>
                    ))}
                  </ul>
                )}
                <div className={styles.buttonContainer}>
                  <Button variant="secondary" onClick={() => { setShowReviewsModal(false); setReplyingToId(null); setReplyText(''); }}>Закрыть</Button>
                </div>
              </div>
            </div>
          )}

          {/* ===== Модальное окно редактирования услуги ===== */}
            {showEditService && (
              <div className={styles.modalOverlay} onClick={() => setShowEditService(false)}>
                <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
                  <h2 className={styles.title}>Редактировать услугу</h2>
                  {serviceCreateMsg && <div className={styles.message}>{serviceCreateMsg}</div>}
                  <form onSubmit={async (e) => {
                    e.preventDefault();
                    setServiceCreateLoading(true);
                    setServiceCreateMsg('');
                    try {
                      await api.put(`/services/UpdateService${editingServiceId}`, {
                        title: editServiceData.title,
                        description: editServiceData.description || null,
                        durationMinutes: editServiceData.durationMinutes,
                        price: parseFloat(editServiceData.price) || 0,
                        currency: editServiceData.currency,
                        categoryId: editServiceData.categoryId ? parseInt(editServiceData.categoryId) : null
                      });
                      setShowEditService(false);
                      const res = await api.get('/services/MyServices');
                      setMyServices(res.data);
                    } catch (err) {
                      setServiceCreateMsg(err.response?.data?.message || 'Ошибка редактирования');
                    } finally {
                      setServiceCreateLoading(false);
                    }
                  }}>
                    <Input label="Название" value={editServiceData.title} onChange={e => setEditServiceData({...editServiceData, title: e.target.value})} required />
                    <Input label="Описание" value={editServiceData.description} onChange={e => setEditServiceData({...editServiceData, description: e.target.value})} />
                    <Input label="Длительность (мин)" type="number" value={editServiceData.durationMinutes} onChange={e => setEditServiceData({...editServiceData, durationMinutes: parseInt(e.target.value)})} required min={10} />
                    <Input label="Цена" type="number" placeholder="0" value={editServiceData.price} onChange={e => setEditServiceData({...editServiceData, price: e.target.value})} required min="0" step="any" />
                    <Input label="Валюта" value={editServiceData.currency} onChange={e => setEditServiceData({...editServiceData, currency: e.target.value})} required />
                    <div className={styles.field}>
                      <label className={styles.label}>Категория</label>
                      <div className={styles.autocompleteWrapper}>
                        <input
                          type="text"
                          placeholder="Введите категорию..."
                          value={categorySearch}
                          onChange={(e) => {
                            const val = e.target.value;
                            setCategorySearch(val);
                            setFilteredCategories(categories.filter(cat => cat.name.toLowerCase().includes(val.toLowerCase())));
                            setShowCategoryDropdown(true);
                            setEditServiceData({...editServiceData, categoryId: ''});
                          }}
                          onFocus={() => {
                            setFilteredCategories(categories);
                            setShowCategoryDropdown(true);
                          }}
                          onBlur={() => setTimeout(() => setShowCategoryDropdown(false), 150)}
                          className={styles.categoryInput}
                        />
                        {showCategoryDropdown && filteredCategories.length > 0 && (
                          <ul className={styles.dropdownList}>
                            {filteredCategories.map(cat => (
                              <li
                                key={cat.id}
                                onMouseDown={() => {
                                  setCategorySearch(cat.name);
                                  setEditServiceData({...editServiceData, categoryId: cat.id.toString()});
                                  setShowCategoryDropdown(false);
                                }}
                                className={styles.dropdownItem}
                              >
                                {cat.name}
                              </li>
                            ))}
                          </ul>
                        )}
                      </div>
                    </div>
                    <div className={styles.buttonContainer}>
                      <Button type="submit" disabled={serviceCreateLoading}>{serviceCreateLoading ? 'Сохранение...' : 'Сохранить'}</Button>
                      <Button variant="secondary" onClick={() => setShowEditService(false)} type="button">Отмена</Button>
                    </div>
                  </form>
                </div>
              </div>
            )}

            {/* ===== Модальное окно подтверждения удаления ===== */}
              {confirmDelete.open && (
                <div className={styles.modalOverlay} onClick={() => setConfirmDelete({ open: false, serviceId: null, title: '' })}>
                  <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
                    <h2 className={styles.title}>Подтверждение удаления</h2>
                    <p className={styles.subtitle}>
                      Вы действительно хотите удалить услугу «{confirmDelete.title}»?
                    </p>
                    <div className={styles.buttonContainer}>
                      <Button
                        variant="secondary"
                        onClick={() => setConfirmDelete({ open: false, serviceId: null, title: '' })}
                      >
                        Отмена
                      </Button>
                      <Button
                        onClick={async () => {
                          try {
                            await api.delete(`/services/DeleteService${confirmDelete.serviceId}`);
                            const res = await api.get('/services/MyServices');
                            setMyServices(res.data);
                          } catch {
                            alert('Ошибка удаления');
                          } finally {
                            setConfirmDelete({ open: false, serviceId: null, title: '' });
                          }
                        }}
                      >
                        Удалить
                      </Button>
                    </div>
                  </div>
                </div>
              )}

              {reviewsModal.open && (
                <div className={styles.modalOverlay} onClick={() => setReviewsModal({ open: false, performerId: null })}>
                  <div className={styles.modal} onClick={e => e.stopPropagation()}>
                    <h2 className={styles.title}>Отзывы о мастере</h2>
                    {loadingReviews ? (
                      <p>Загрузка...</p>
                    ) : reviews.length === 0 ? (
                      <p>Пока нет отзывов</p>
                    ) : (
                      <ul className={styles.reviewsList}>
                        {reviews.map(r => (
                          <li key={r.id} className={styles.reviewItem}>
                            <div className={styles.reviewHeader}>
                              <span className={styles.reviewUser}>{r.userName}</span>
                              <span className={styles.reviewRating}>
                                {[1,2,3,4,5].map(star => (
                                  <span key={star} className={star <= r.rating ? styles.starFilled : styles.starEmpty}>★</span>
                                ))}
                              </span>
                            </div>
                            {r.comment && <p className={styles.reviewComment}>{r.comment}</p>}
                            <span className={styles.reviewDate}>{new Date(r.createdAt).toLocaleDateString()}</span>
                            {/* Кнопка «Ответить» видна только если текущий пользователь — этот мастер */}
                            {user?.performerId === reviewsModal.performerId && (
                              <button
                                className={styles.replyButton}
                                onClick={() => {
                                  // TODO: логика ответа
                                }}
                              >
                                Ответить
                              </button>
                            )}
                          </li>
                        ))}
                      </ul>
                    )}
                    <div className={styles.buttonContainer}>
                      <Button variant="secondary" onClick={() => setReviewsModal({ open: false, performerId: null })}>
                        Закрыть
                      </Button>
                    </div>
                  </div>
                </div>
              )}

              {/* Модальное окно графика */}
              {showScheduleModal && (
                <div className={styles.modalOverlay} onClick={() => setShowScheduleModal(false)}>
                  <div className={styles.modal} onClick={e => e.stopPropagation()}>
                    <h2 className={styles.title}>
                      {editingDay !== null ? ['Пн','Вт','Ср','Чт','Пт','Сб','Вс'][editingDay] : ''}
                    </h2>

                    <div className={styles.timeRow}>
                      <label className={styles.timeLabel}>Начало:</label>
                      <div className={styles.timeInputGroup}>
                        <button type="button" className={styles.timeArrow} onClick={() => {
                          let [h,m] = tempStartStr.split(':').map(Number);
                          let total = h*60+m - 10;
                          if (total < 0) total = 0;
                          const nh = Math.floor(total/60);
                          const nm = total % 60;
                          setTempStartStr(`${String(nh).padStart(2,'0')}:${String(nm).padStart(2,'0')}`);
                        }}>−10</button>
                        <input
                          type="text"
                          value={tempStartStr}
                          onChange={(e) => {
                            let val = e.target.value.replace(/[^0-9:]/g, '');
                            if (val.length === 2 && !val.includes(':')) val += ':';
                            if (val.length > 5) val = val.slice(0,5);
                            setTempStartStr(val);
                          }}
                          onBlur={() => {
                            const rounded = roundUpToNearest10(tempStartStr);
                            setTempStartStr(rounded);
                          }}
                          placeholder="09:00"
                          className={styles.timeInput}
                        />
                        <button type="button" className={styles.timeArrow} onClick={() => {
                          let [h,m] = tempStartStr.split(':').map(Number);
                          let total = h*60+m + 10;
                          if (total >= 1440) total = 1430;
                          const nh = Math.floor(total/60);
                          const nm = total % 60;
                          setTempStartStr(`${String(nh).padStart(2,'0')}:${String(nm).padStart(2,'0')}`);
                        }}>+10</button>
                      </div>
                    </div>

                    <div className={styles.timeRow}>
                      <label className={styles.timeLabel}>Конец:</label>
                      <div className={styles.timeInputGroup}>
                        <button type="button" className={styles.timeArrow} onClick={() => {
                          let [h,m] = tempEndStr.split(':').map(Number);
                          let total = h*60+m - 10;
                          if (total < 0) total = 0;
                          const nh = Math.floor(total/60);
                          const nm = total % 60;
                          setTempEndStr(`${String(nh).padStart(2,'0')}:${String(nm).padStart(2,'0')}`);
                        }}>−10</button>
                        <input
                          type="text"
                          value={tempEndStr}
                          onChange={(e) => {
                            let val = e.target.value.replace(/[^0-9:]/g, '');
                            if (val.length === 2 && !val.includes(':')) val += ':';
                            if (val.length > 5) val = val.slice(0,5);
                            setTempEndStr(val);
                          }}
                          onBlur={() => {
                            const rounded = roundUpToNearest10(tempEndStr);
                            setTempEndStr(rounded);
                          }}
                          placeholder="18:00"
                          className={styles.timeInput}
                        />
                        <button type="button" className={styles.timeArrow} onClick={() => {
                          let [h,m] = tempEndStr.split(':').map(Number);
                          let total = h*60+m + 10;
                          if (total >= 1440) total = 1430;
                          const nh = Math.floor(total/60);
                          const nm = total % 60;
                          setTempEndStr(`${String(nh).padStart(2,'0')}:${String(nm).padStart(2,'0')}`);
                        }}>+10</button>
                      </div>
                    </div>

                    <div className={styles.buttonContainer}>
                      <Button type="button" onClick={async () => {
                        // Проверка формата перед отправкой
                        if (!/^\d{2}:\d{2}$/.test(tempStartStr) || !/^\d{2}:\d{2}$/.test(tempEndStr)) {
                          alert('Введите время в формате ЧЧ:ММ');
                          return;
                        }
                        const startTime = `${tempStartStr}:00`;
                        const endTime = `${tempEndStr}:00`;
                        try {
                          await api.put('/schedule', {
                            dayOfWeek: (editingDay + 1) % 7,
                            startTime,
                            endTime,
                            isRemoteWork: false
                          });
                          const res = await api.get('/schedule');
                          setSchedule(res.data);
                          setShowScheduleModal(false);
                        } catch (err) {
                          alert(err.response?.data?.message || 'Ошибка сохранения');
                        }
                      }}>
                        Сохранить
                      </Button>
                      <Button variant="secondary" onClick={() => setShowScheduleModal(false)} type="button">
                        Отмена
                      </Button>
                    </div>
                  </div>
                </div>
              )}

              {/* ===== Модальное окно написания отзыва ===== */}
              {reviewModal.open && (
                <div className={styles.modalOverlay} onClick={() => setReviewModal_new({ open: false, order: null })}>
                  <div className={styles.modal} onClick={e => e.stopPropagation()}>
                    <h2 className={styles.title}>Оставить отзыв</h2>
                    {reviewModal.order && (
                      <p className={styles.subtitle}>
                        Услуга: {reviewModal.order.services?.map(s => s.title).join(', ')}<br />
                        Мастер: {reviewModal.order.performerName}
                      </p>
                    )}
                    {reviewMsg && (
                      <div className={styles.message} style={{ background: reviewMsg.includes('успешно') ? 'rgba(75,160,90,0.08)' : 'rgba(231,113,125,0.08)', color: reviewMsg.includes('успешно') ? '#3A7D44' : '#D45F6B', borderLeftColor: reviewMsg.includes('успешно') ? '#4BA05A' : '#E7717D' }}>
                        {reviewMsg}
                      </div>
                    )}
                    <div className={styles.field} style={{ marginBottom: 16 }}>
                      <label className={styles.label}>Оценка</label>
                      <div style={{ display: 'flex', gap: 6, marginTop: 6 }}>
                        {[1, 2, 3, 4, 5].map(star => (
                          <span
                            key={star}
                            style={{ fontSize: 32, cursor: 'pointer', color: star <= (reviewHover || reviewRating) ? '#C4956A' : '#DDD0C6', transition: 'color 0.1s' }}
                            onClick={() => setReviewRating(star)}
                            onMouseEnter={() => setReviewHover(star)}
                            onMouseLeave={() => setReviewHover(0)}
                          >★</span>
                        ))}
                      </div>
                    </div>
                    <div className={styles.field}>
                      <label className={styles.label}>Комментарий (необязательно)</label>
                      <textarea
                        className={styles.replyInput}
                        value={reviewComment}
                        onChange={e => setReviewComment(e.target.value)}
                        placeholder="Расскажите о своём опыте..."
                        rows={4}
                        maxLength={2000}
                        style={{ marginTop: 6 }}
                      />
                    </div>
                    <div className={styles.buttonContainer}>
                      <Button
                        disabled={reviewLoading || reviewRating === 0}
                        onClick={async () => {
                          setReviewLoading(true);
                          setReviewMsg('');
                          try {
                            await api.post('/review/CreateReview', {
                              toPerformerId: reviewModal.order.performerId,
                              rating: reviewRating,
                              comment: reviewComment || null,
                              serviceId: reviewModal.order.services?.[0]?.id ?? null,
                            });
                            setReviewMsg('Отзыв успешно отправлен!');
                            setTimeout(() => setReviewModal_new({ open: false, order: null }), 1500);
                          } catch (err) {
                            setReviewMsg(err.response?.data?.error || 'Ошибка отправки отзыва');
                          } finally {
                            setReviewLoading(false);
                          }
                        }}
                      >
                        {reviewLoading ? 'Отправка...' : 'Отправить'}
                      </Button>
                      <Button variant="secondary" onClick={() => setReviewModal_new({ open: false, order: null })}>Отмена</Button>
                    </div>
                  </div>
                </div>
              )}

              {showCreateBusiness && (
              <CreateBusinessModal
                onClose={() => {
                  setShowCreateBusiness(false);
                  setPendingModePassword(null);
                }}
                onSuccess={async () => {
                  setDashboardKey(prev => prev + 1);
                  setShowCreateBusiness(false);
                  // Если создание компании запущено из смены режима — переключаем режим
                  if (pendingModePassword !== null) {
                    try {
                      await api.put('/Profile/change-work-mode', {
                        isRemoteWorker: false,
                        ...(pendingModePassword && { password: pendingModePassword }),
                      });
                      await updateUser();
                      setActiveTab('business');
                    } catch {
                      // режим не переключился — бизнес создан, можно попробовать вручную
                    } finally {
                      setPendingModePassword(null);
                    }
                  }
                }}
              />
            )}

            {/* ===== Модальное окно смены режима работы ===== */}
            {showWorkModeModal && (
              <div className={styles.modalOverlay} onClick={() => setShowWorkModeModal(false)}>
                <div className={styles.modal} onClick={e => e.stopPropagation()}>
                  <h2 className={styles.title}>
                    {user?.isRemoteWorker ? 'Перейти в стационарный режим' : 'Перейти в выездной режим'}
                  </h2>
                  <p className={styles.subtitle}>
                    {user?.isRemoteWorker
                      ? user?.businessAddressText
                        ? `Будет восстановлен стационарный режим по адресу: ${user.businessAddressText}. Введите пароль для подтверждения.`
                        : 'Для работы в стационарном режиме необходимо создать компанию с адресом. Введите пароль и нажмите «Продолжить» — откроется форма создания компании.'
                      : 'Вы переключитесь в режим выездного мастера. Записи в рамках компании останутся.'}
                  </p>
                  {workModeMsg && (
                    <div className={styles.message} style={{ background: 'rgba(231,113,125,0.08)', color: '#D45F6B', borderLeftColor: '#E7717D' }}>
                      {workModeMsg}
                    </div>
                  )}
                  <div className={styles.field} style={{ marginBottom: 0 }}>
                    <label className={styles.label}>Пароль для подтверждения</label>
                    <input
                      type="password"
                      value={workModePassword}
                      onChange={e => setWorkModePassword(e.target.value)}
                      className={styles.categoryInput}
                      placeholder="Введите пароль"
                      autoFocus
                    />
                  </div>
                  <div className={styles.buttonContainer}>
                    {user?.isRemoteWorker ? (
                      // remote → offline
                      user?.businessAddressText ? (
                        // Адрес уже сохранён — просто переключаем режим
                        <Button
                          disabled={workModeLoading || !workModePassword.trim()}
                          onClick={async () => {
                            setWorkModeLoading(true);
                            setWorkModeMsg('');
                            try {
                              await api.put('/Profile/change-work-mode', {
                                isRemoteWorker: false,
                                password: workModePassword,
                              });
                              await updateUser();
                              setShowWorkModeModal(false);
                              setActiveTab('business');
                            } catch (err) {
                              setWorkModeMsg(err.response?.data || 'Неверный пароль или ошибка сервера');
                            } finally {
                              setWorkModeLoading(false);
                            }
                          }}
                        >
                          {workModeLoading ? 'Подождите...' : 'Подтвердить'}
                        </Button>
                      ) : (
                        // Адреса нет — нужно создать компанию
                        <Button
                          disabled={workModeLoading || !workModePassword.trim()}
                          onClick={() => {
                            setPendingModePassword(workModePassword);
                            setShowWorkModeModal(false);
                            setShowCreateBusiness(true);
                          }}
                        >
                          Продолжить
                        </Button>
                      )
                    ) : (
                      // offline → remote: сразу меняем режим
                      <Button
                        disabled={workModeLoading || !workModePassword.trim()}
                        onClick={async () => {
                          setWorkModeLoading(true);
                          setWorkModeMsg('');
                          try {
                            await api.put('/Profile/change-work-mode', {
                              isRemoteWorker: true,
                              password: workModePassword,
                            });
                            await updateUser();
                            setShowWorkModeModal(false);
                            setActiveTab('work');
                          } catch (err) {
                            setWorkModeMsg(err.response?.data || 'Неверный пароль или ошибка сервера');
                          } finally {
                            setWorkModeLoading(false);
                          }
                        }}
                      >
                        {workModeLoading ? 'Подождите...' : 'Подтвердить'}
                      </Button>
                    )}
                    <Button variant="secondary" onClick={() => setShowWorkModeModal(false)}>Отмена</Button>
                  </div>
                </div>
              </div>
            )}
      </main>
    </div>
  );
};

export default ProfilePage;