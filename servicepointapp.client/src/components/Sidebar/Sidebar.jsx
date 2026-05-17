import { Link, useLocation } from 'react-router-dom';
import styles from './Sidebar.module.css';

const mainItems = [
  { label: 'Главная',   path: '/' },
  { label: 'Услуги',    path: '/services' },
  { label: 'Компании',  path: '/companies' },
  { label: 'Помощь',    path: '/help' },
];

const Sidebar = ({ open, onClose }) => {
  const location = useLocation();

  const isActive = (path) => location.pathname === path.split('?')[0];

  return (
    <>
      <div
        className={`${styles.overlay} ${open ? styles.overlayVisible : ''}`}
        onClick={onClose}
      />
      <aside className={`${styles.sidebar} ${open ? styles.open : ''}`}>
        <div className={styles.logo}>
          <Link to="/" onClick={onClose} className={styles.logoText}>
            ServicePoint
          </Link>
        </div>

        <nav className={styles.nav}>
          {mainItems.map(item => (
            <Link
              key={item.path}
              to={item.path}
              className={`${styles.navLink} ${isActive(item.path) ? styles.active : ''}`}
              onClick={onClose}
            >
              {item.label}
            </Link>
          ))}
        </nav>
      </aside>
    </>
  );
};

export default Sidebar;
