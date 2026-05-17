import styles from './CalendarPlaceholder.module.css';

const CalendarPlaceholder = () => (
  <div className={styles.card}>
    <h2 className={styles.cardTitle}>Предстоящие записи</h2>
    <div className={styles.placeholderInner}>
      <div className={styles.placeholderIcon}>📅</div>
      <p className={styles.placeholder}>Здесь будут отображаться ближайшие записи</p>
    </div>
  </div>
);

export default CalendarPlaceholder;
