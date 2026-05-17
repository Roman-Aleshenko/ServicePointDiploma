import styles from './CalendarPlaceholder.module.css';

const CalendarPlaceholder = () => (
  <div className={styles.card}>
    <h2 className={styles.cardTitle}>Предстоящие записи</h2>
    <p className={styles.placeholder}>Здесь будут отображаться ближайшие заказы.</p>
  </div>
);

export default CalendarPlaceholder;