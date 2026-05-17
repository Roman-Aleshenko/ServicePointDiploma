import { useState, useEffect, useRef } from 'react';
import api from '../../services/api';
import styles from './BusinessCalendar.module.css';

const MONTHS = ['Январь','Февраль','Март','Апрель','Май','Июнь','Июль','Август','Сентябрь','Октябрь','Ноябрь','Декабрь'];
const WEEK_DAYS = ['Пн','Вт','Ср','Чт','Пт','Сб','Вс'];

const STATUS_LABELS = { Created: 'Ожидает', InProgress: 'В работе', Completed: 'Завершён', Cancelled: 'Отменён', PendingCompletion: 'Ожидает подтверждения' };
const STATUS_COLORS = { Created: styles.statusCreated, InProgress: styles.statusInProgress, Completed: styles.statusCompleted, Cancelled: styles.statusCancelled, PendingCompletion: styles.statusPendingCompletion };

const fmt = (date) => new Date(date).toLocaleTimeString('ru-RU', { hour: '2-digit', minute: '2-digit', timeZone: 'UTC' });
const fmtSlot = (startDate, durationMinutes) => {
  const start = new Date(startDate);
  const end = new Date(start.getTime() + durationMinutes * 60000);
  return `${fmt(start)} – ${fmt(end)}`;
};

const BusinessCalendar = () => {
  const today = new Date();
  const [year, setYear] = useState(today.getUTCFullYear());
  const [month, setMonth] = useState(today.getUTCMonth()); // 0-indexed, UTC
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(false);
  const [selectedDay, setSelectedDay] = useState(today.getUTCDate());

  // Cancel modal state
  const [cancelModal, setCancelModal] = useState({ open: false, orderId: null });
  const [cancelReason, setCancelReason] = useState('');
  const [cancelLoading, setCancelLoading] = useState(false);
  const [cancelError, setCancelError] = useState('');
  const reasonRef = useRef(null);

  // Complete request state
  const [completingId, setCompletingId] = useState(null);

  const fetchOrders = async () => {
    setLoading(true);
    try {
      const { data } = await api.get(`/orders/performer/month?year=${year}&month=${month + 1}`);
      setOrders(data);
    } catch {
      setOrders([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchOrders(); }, [year, month]);

  const openCancelModal = (orderId) => {
    setCancelModal({ open: true, orderId });
    setCancelReason('');
    setCancelError('');
    setTimeout(() => reasonRef.current?.focus(), 50);
  };

  const closeCancelModal = () => {
    setCancelModal({ open: false, orderId: null });
    setCancelReason('');
    setCancelError('');
  };

  const requestCompletion = async (orderId) => {
    setCompletingId(orderId);
    try {
      await api.put(`/orders/${orderId}/request-completion`);
      fetchOrders();
    } catch {
      // ignore
    } finally {
      setCompletingId(null);
    }
  };

  const submitCancel = async () => {
    if (cancelReason.trim().length < 5) {
      setCancelError('Укажите причину отмены (минимум 5 символов)');
      return;
    }
    setCancelLoading(true);
    setCancelError('');
    try {
      await api.put(`/orders/${cancelModal.orderId}/cancel-by-performer`, { reason: cancelReason.trim() });
      closeCancelModal();
      fetchOrders();
    } catch (err) {
      setCancelError(err.response?.data?.message || err.response?.data || 'Не удалось отменить заказ');
    } finally {
      setCancelLoading(false);
    }
  };

  // Группировка по UTC-дню месяца
  const ordersByDay = {};
  orders.forEach(order => {
    const d = new Date(order.startTime).getUTCDate();
    if (!ordersByDay[d]) ordersByDay[d] = [];
    ordersByDay[d].push(order);
  });

  const daysInMonth = new Date(year, month + 1, 0).getDate();
  // Смещение: понедельник = 0. JS getDay(): 0=Вс, 1=Пн...
  const firstDow = new Date(year, month, 1).getDay();
  const startOffset = firstDow === 0 ? 6 : firstDow - 1;

  const prevMonth = () => {
    if (month === 0) { setMonth(11); setYear(y => y - 1); }
    else setMonth(m => m - 1);
    setSelectedDay(null);
  };
  const nextMonth = () => {
    if (month === 11) { setMonth(0); setYear(y => y + 1); }
    else setMonth(m => m + 1);
    setSelectedDay(null);
  };

  const isToday = (day) =>
    day === today.getUTCDate() && month === today.getUTCMonth() && year === today.getUTCFullYear();

  const selectedOrders = selectedDay ? (ordersByDay[selectedDay] || []) : [];

  return (
    <>
    {cancelModal.open && (
      <div className={styles.cancelOverlay} onClick={closeCancelModal}>
        <div className={styles.cancelModal} onClick={e => e.stopPropagation()}>
          <h3 className={styles.cancelTitle}>Отмена заказа</h3>
          <p className={styles.cancelDesc}>Укажите причину отмены. Клиент получит уведомление на почту и в чат.</p>
          <textarea
            ref={reasonRef}
            className={styles.cancelTextarea}
            placeholder="Опишите причину отмены..."
            value={cancelReason}
            onChange={e => setCancelReason(e.target.value)}
            rows={4}
          />
          {cancelError && <div className={styles.cancelError}>{cancelError}</div>}
          <div className={styles.cancelActions}>
            <button className={styles.cancelSubmitBtn} onClick={submitCancel} disabled={cancelLoading}>
              {cancelLoading ? 'Отменяем...' : 'Подтвердить отмену'}
            </button>
            <button className={styles.cancelBackBtn} onClick={closeCancelModal} disabled={cancelLoading}>
              Назад
            </button>
          </div>
        </div>
      </div>
    )}
    <div className={styles.card}>
      {/* Заголовок */}
      <div className={styles.header}>
        <h2 className={styles.cardTitle}>Расписание</h2>
        <div className={styles.nav}>
          <button className={styles.navBtn} onClick={prevMonth}>‹</button>
          <span className={styles.monthLabel}>{MONTHS[month]} {year}</span>
          <button className={styles.navBtn} onClick={nextMonth}>›</button>
        </div>
      </div>

      {/* Дни недели */}
      <div className={styles.weekRow}>
        {WEEK_DAYS.map(d => <span key={d} className={styles.weekDay}>{d}</span>)}
      </div>

      {/* Сетка дней */}
      {loading ? (
        <div className={styles.loadingMsg}>Загрузка расписания...</div>
      ) : (
        <div className={styles.calendarGrid}>
          {Array.from({ length: startOffset }).map((_, i) => (
            <div key={`e-${i}`} className={styles.emptyCell} />
          ))}
          {Array.from({ length: daysInMonth }).map((_, i) => {
            const day = i + 1;
            const dayOrders = ordersByDay[day] || [];
            const selected = selectedDay === day;
            const todayFlag = isToday(day);
            return (
              <div
                key={day}
                onClick={() => setSelectedDay(selected ? null : day)}
                className={[
                  styles.dayCell,
                  todayFlag   ? styles.today    : '',
                  selected    ? styles.selected : '',
                  dayOrders.length > 0 ? styles.hasOrders : '',
                ].join(' ')}
              >
                <span className={styles.dayNum}>{day}</span>
                {dayOrders.length > 0 && (
                  <span className={styles.badge}>{dayOrders.length}</span>
                )}
                {/* Точки услуг (до 3) */}
                {dayOrders.length > 0 && (
                  <div className={styles.dots}>
                    {dayOrders.slice(0, 3).map((_, idx) => (
                      <span key={idx} className={styles.dot} />
                    ))}
                  </div>
                )}
              </div>
            );
          })}
        </div>
      )}

      {/* Панель выбранного дня */}
      {selectedDay && (
        <div className={styles.dayPanel}>
          <div className={styles.dayPanelTitle}>
            {selectedDay} {MONTHS[month].toLowerCase()}{isToday(selectedDay) ? ' — сегодня' : ''}
          </div>
          {selectedOrders.length === 0 ? (
            <div className={styles.noOrders}>Нет записей на этот день</div>
          ) : (
            <div className={styles.orderList}>
              {selectedOrders.map(order => (
                <div key={order.id} className={styles.orderRow}>
                  <div className={styles.orderTime}>{fmtSlot(order.startTime, order.totalDurationMinutes)}</div>
                  <div className={styles.orderBody}>
                    <div className={styles.orderCustomer}>{order.customerName || 'Клиент'}</div>
                    <div className={styles.orderServices}>
                      {order.services.map(s => s.title).join(' · ')}
                    </div>
                    <div className={styles.orderMeta}>
                      <span className={styles.orderDur}>{order.totalDurationMinutes} мин</span>
                      <span className={styles.orderPhone}>{order.customerPhone}</span>
                    </div>
                  </div>
                  <div className={styles.orderRight}>
                    <span className={styles.orderPrice}>{order.totalPrice.toLocaleString('ru-RU')} ₽</span>
                    <span className={[styles.statusBadge, STATUS_COLORS[order.status] || ''].join(' ')}>
                      {STATUS_LABELS[order.status] || order.status}
                    </span>
                    {(order.status === 'Created' || order.status === 'InProgress') && (
                      <>
                        <button
                          className={styles.orderCompleteBtn}
                          disabled={completingId === order.id}
                          onClick={() => requestCompletion(order.id)}
                        >
                          {completingId === order.id ? '...' : 'Завершить'}
                        </button>
                        <button
                          className={styles.orderCancelBtn}
                          onClick={() => openCancelModal(order.id)}
                        >
                          Отменить
                        </button>
                      </>
                    )}
                    {order.status === 'PendingCompletion' && (
                      <button
                        className={styles.orderCancelBtn}
                        onClick={() => openCancelModal(order.id)}
                      >
                        Отменить
                      </button>
                    )}
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      )}
    </div>
    </>
  );
};

export default BusinessCalendar;
