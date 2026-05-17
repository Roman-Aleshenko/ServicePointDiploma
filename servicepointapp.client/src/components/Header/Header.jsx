import { useState, useEffect, useRef, useCallback } from 'react';
import { Link, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import SettingsModal from '../SettingsModal/SettingsModal';
import api from '../../services/api';
import styles from './Header.module.css';

const Header = ({ onMenuToggle }) => {
  const { user, logout } = useAuth();
  const [profileOpen, setProfileOpen] = useState(false);
  const [showLogoutModal, setShowLogoutModal] = useState(false);
  const [showSettingsModal, setShowSettingsModal] = useState(false);

  // Search state
  const [searchQuery, setSearchQuery] = useState('');
  const [suggestions, setSuggestions] = useState([]);
  const [suggestionsOpen, setSuggestionsOpen] = useState(false);
  const debounceRef = useRef(null);
  const searchRef = useRef(null);

  const navigate = useNavigate();
  const location = useLocation();
  const profileRef = useRef(null);
  const isHome = location.pathname === '/';

  useEffect(() => {
    const handleClickOutside = (e) => {
      if (profileRef.current && !profileRef.current.contains(e.target)) {
        setProfileOpen(false);
      }
      if (searchRef.current && !searchRef.current.contains(e.target)) {
        setSuggestionsOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const fetchSuggestions = useCallback(async (q) => {
    if (!q.trim()) { setSuggestions([]); setSuggestionsOpen(false); return; }
    try {
      const city = user?.city || '';
      const { data } = await api.get(`/services/autocomplete?q=${encodeURIComponent(q)}${city ? `&city=${encodeURIComponent(city)}` : ''}`);
      setSuggestions(data);
      setSuggestionsOpen(data.length > 0);
    } catch {
      setSuggestions([]);
    }
  }, [user?.city]);

  const handleSearchChange = (e) => {
    const val = e.target.value;
    setSearchQuery(val);
    clearTimeout(debounceRef.current);
    debounceRef.current = setTimeout(() => fetchSuggestions(val), 280);
  };

  const handleSearchSubmit = (e) => {
    e?.preventDefault();
    setSuggestionsOpen(false);
    if (searchQuery.trim()) {
      navigate(`/services?q=${encodeURIComponent(searchQuery.trim())}`);
    } else {
      navigate('/services');
    }
  };

  const handleSuggestionClick = (s) => {
    setSearchQuery(s.title);
    setSuggestionsOpen(false);
    navigate(`/services?q=${encodeURIComponent(s.title)}`);
  };

  const handleLogoutConfirm = () => {
    logout();
    setProfileOpen(false);
    setShowLogoutModal(false);
    navigate('/login');
  };

  return (
    <header className={styles.header}>
      <div className={styles.left}>
        <button className={styles.menuButton} onClick={onMenuToggle} aria-label="Меню">
          <span className={styles.menuIcon}></span>
        </button>
        <Link to="/" className={styles.logo}>ServicePoint</Link>
      </div>

      <div className={styles.center}>
        {isHome && (
          <form
            className={styles.searchWrapper}
            onSubmit={handleSearchSubmit}
            ref={searchRef}
          >
            <div className={styles.searchContainer}>
              <input
                type="text"
                className={styles.searchInput}
                placeholder="Поиск услуг..."
                value={searchQuery}
                onChange={handleSearchChange}
                onFocus={() => suggestions.length > 0 && setSuggestionsOpen(true)}
                autoComplete="off"
              />
              <button type="submit" className={styles.searchButton} aria-label="Поиск">
                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.2">
                  <circle cx="11" cy="11" r="8"/>
                  <path d="M21 21l-4.35-4.35"/>
                </svg>
              </button>
            </div>

            {suggestionsOpen && suggestions.length > 0 && (
              <ul className={styles.suggestionsList}>
                {suggestions.map(s => (
                  <li
                    key={s.id}
                    className={styles.suggestionItem}
                    onMouseDown={() => handleSuggestionClick(s)}
                  >
                    <div className={styles.suggestionTitle}>{s.title}</div>
                    <div className={styles.suggestionMeta}>
                      <span>{s.performerName}</span>
                      {s.performerCity && <span className={styles.suggestionCity}>{s.performerCity}</span>}
                      {s.isRemote && <span className={styles.suggestionRemote}>Выездной</span>}
                    </div>
                  </li>
                ))}
              </ul>
            )}
          </form>
        )}
      </div>

      <div className={styles.right}>
        <div className={styles.profileWrapper} ref={profileRef}>
          <button className={styles.profileButton} onClick={() => setProfileOpen(!profileOpen)} aria-label="Профиль">
            <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
              <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/>
              <circle cx="12" cy="7" r="4"/>
            </svg>
            {user && <span className={styles.userName}>{user.name || user.email}</span>}
          </button>

          {profileOpen && (
            <div className={styles.dropdown}>
              {user?.role === 'Admin' && (
                <Link to="/admin" className={styles.dropdownItem} onClick={() => setProfileOpen(false)}>Панель администратора</Link>
              )}
              <Link to="/profile" className={styles.dropdownItem} onClick={() => setProfileOpen(false)}>Профиль</Link>
              <Link to="/profile?tab=orders" className={styles.dropdownItem} onClick={() => setProfileOpen(false)}>Мои заказы</Link>
              <Link to="/profile?tab=favorites" className={styles.dropdownItem} onClick={() => setProfileOpen(false)}>Избранное</Link>
              <Link to="/chat" className={styles.dropdownItem} onClick={() => setProfileOpen(false)}>Чат</Link>
              <button className={styles.dropdownItem} onClick={() => { setProfileOpen(false); setShowSettingsModal(true); }}>Настройки</button>
              <button className={styles.dropdownItem} onClick={() => { setProfileOpen(false); setShowLogoutModal(true); }}>Выйти</button>
            </div>
          )}
        </div>
      </div>

      {showLogoutModal && (
        <div className={styles.modalOverlay} onClick={() => setShowLogoutModal(false)}>
          <div className={styles.modal} onClick={e => e.stopPropagation()}>
            <button className={styles.modalClose} onClick={() => setShowLogoutModal(false)}>✕</button>
            <h2 className={styles.modalTitle}>Выход из аккаунта</h2>
            <p className={styles.modalText}>Вы уверены, что хотите выйти?</p>
            <div className={styles.modalActions}>
              <button className={styles.primaryButton} onClick={handleLogoutConfirm}>Выйти</button>
              <button className={styles.secondaryButton} onClick={() => setShowLogoutModal(false)}>Отмена</button>
            </div>
          </div>
        </div>
      )}

      {showSettingsModal && (
        <SettingsModal onClose={() => setShowSettingsModal(false)} />
      )}
    </header>
  );
};

export default Header;
