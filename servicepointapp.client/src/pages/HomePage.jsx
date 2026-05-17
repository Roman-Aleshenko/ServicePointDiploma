import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import {
  Scissors, Hammer, Monitor, BookOpen,
  Sparkles, Zap, Camera, Truck, HeartPulse, PartyPopper,
} from 'lucide-react';
import Header from '../components/Header/Header';
import Sidebar from '../components/Sidebar/Sidebar';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';
import styles from './HomePage.module.css';

const categoryIcons = {
  'Красота и уход':          <Scissors     size={28} strokeWidth={1.6} />,
  'Ремонт и отделка':        <Hammer       size={28} strokeWidth={1.6} />,
  'IT и техника':            <Monitor      size={28} strokeWidth={1.6} />,
  'Обучение и репетиторы':   <BookOpen     size={28} strokeWidth={1.6} />,
  'Клининг и уборка':        <Sparkles     size={28} strokeWidth={1.6} />,
  'Сантехника и электрика':  <Zap          size={28} strokeWidth={1.6} />,
  'Фото и видео съёмка':     <Camera       size={28} strokeWidth={1.6} />,
  'Доставка и грузоперевозки': <Truck      size={28} strokeWidth={1.6} />,
  'Спорт и здоровье':        <HeartPulse   size={28} strokeWidth={1.6} />,
  'Праздники и мероприятия': <PartyPopper  size={28} strokeWidth={1.6} />,
};

const HomePage = () => {
  const { user } = useAuth();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [categories, setCategories] = useState([]);
  const navigate = useNavigate();

  useEffect(() => {
    api.get('/categories')
      .then(res => setCategories(res.data))
      .catch(err => console.error('Ошибка загрузки категорий:', err));
  }, []);

  const handleBecomeMasterClick = () => {
    navigate('/profile?open=becomePerformer');
  };

  return (
    <div className={styles.page}>
      <Header onMenuToggle={() => setSidebarOpen(!sidebarOpen)} />
      <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />

      <main className={styles.main}>
        <div className={styles.hero}>
          <h1 className={styles.heroTitle}>Добро пожаловать в ServicePoint</h1>
          <p className={styles.heroSubtitle}>
            Найдите идеального мастера для любой задачи — от ремонта до красоты.
            Бронируйте услуги в пару кликов.
          </p>
          <div className={styles.heroActions}>
            <Link to="/services" className={styles.primaryButton}>Найти услугу</Link>
            {!user?.performerId ? (
              <button onClick={handleBecomeMasterClick} className={styles.secondaryButton}>
                Стать мастером
              </button>
            ) : null}
          </div>
        </div>

        <section className={styles.categories}>
          <h2 className={styles.sectionTitle}>Популярные категории</h2>
          <div className={styles.categoryGrid}>
            {categories.map(cat => (
              <Link
                key={cat.id}
                to={`/services?categoryId=${cat.id}`}
                className={styles.categoryCard}
              >
                <span className={styles.categoryIcon}>
                  {categoryIcons[cat.name] ?? <Sparkles size={28} strokeWidth={1.6} />}
                </span>
                <p className={styles.categoryName}>{cat.name}</p>
              </Link>
            ))}
          </div>
        </section>
      </main>
    </div>
  );
};

export default HomePage;