import { useState, useEffect } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import Input from '../UI/Input';
import styles from './AddServiceModal.module.css';

const AddServiceModal = ({ businessId, onClose, onSuccess }) => {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [duration, setDuration] = useState('');
  const [price, setPrice] = useState('');
  const [currency, setCurrency] = useState('RUB');
  const [categoryId, setCategoryId] = useState('');
  const [performerId, setPerformerId] = useState('');
  const [employees, setEmployees] = useState([]);
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState('');

  useEffect(() => {
    const fetchData = async () => {
      try {
        const [empRes, catRes] = await Promise.all([
          api.get(`/business/${businessId}/performers`),
          api.get('/categories'),
        ]);
        setEmployees(empRes.data);
        setCategories(catRes.data);
      } catch {
        // ignore fetch errors on modal open
      }
    };
    fetchData();
  }, [businessId]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!title.trim() || !duration || !price || !performerId) {
      setErrorMsg('Пожалуйста, заполните все обязательные поля');
      return;
    }
    setLoading(true);
    setErrorMsg('');
    try {
      await api.post(`/business/${businessId}/services`, {
        title,
        description,
        durationMinutes: parseInt(duration),
        price: parseFloat(price),
        currency,
        categoryId: categoryId ? parseInt(categoryId) : null,
        performerId: parseInt(performerId),
      });
      onSuccess();
      onClose();
    } catch (err) {
      setErrorMsg(err.response?.data?.message || 'Ошибка создания услуги');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className={styles.overlay} onClick={onClose}>
      <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
        <h2 className={styles.title}>Новая услуга компании</h2>
        {errorMsg && <div className={styles.error}>{errorMsg}</div>}
        <form onSubmit={handleSubmit}>
          <Input label="Название" value={title} onChange={e => setTitle(e.target.value)} required />
          <Input label="Описание" value={description} onChange={e => setDescription(e.target.value)} />
          <Input label="Длительность (мин)" type="number" value={duration} onChange={e => setDuration(e.target.value)} required min={5} />
          <Input label="Цена" type="number" value={price} onChange={e => setPrice(e.target.value)} required min="0" step="any" />

          <div className={styles.selectWrapper}>
            <label className={styles.label}>Валюта</label>
            <select className={styles.select} value={currency} onChange={e => setCurrency(e.target.value)}>
              <option value="RUB">RUB — Рубль</option>
              <option value="USD">USD — Доллар</option>
              <option value="EUR">EUR — Евро</option>
            </select>
          </div>

          <div className={styles.selectWrapper}>
            <label className={styles.label}>Категория</label>
            <select className={styles.select} value={categoryId} onChange={e => setCategoryId(e.target.value)}>
              <option value="">Без категории</option>
              {categories.map(c => (
                <option key={c.id} value={c.id}>{c.name}</option>
              ))}
            </select>
          </div>

          <div className={styles.selectWrapper}>
            <label className={styles.label}>Мастер *</label>
            <select
              value={performerId}
              onChange={e => setPerformerId(e.target.value)}
              required
              className={styles.select}
            >
              <option value="">Выберите мастера</option>
              {employees.map(emp => (
                <option key={emp.id} value={emp.id}>{emp.name || `Мастер ${emp.id}`}</option>
              ))}
            </select>
          </div>

          <div className={styles.buttons}>
            <Button type="submit" disabled={loading}>
              {loading ? 'Создание...' : 'Создать'}
            </Button>
            <Button variant="secondary" onClick={onClose} type="button">Отмена</Button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default AddServiceModal;
