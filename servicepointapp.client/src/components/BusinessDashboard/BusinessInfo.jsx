import { useState } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import Input from '../UI/Input';
import styles from './BusinessInfo.module.css';

const BusinessInfo = ({ business, onUpdate }) => {
  const [editing, setEditing] = useState(false);
  const [name, setName] = useState(business.name);
  const [description, setDescription] = useState(business.description || '');
  const [address, setAddress] = useState(business.addressText);
  const [loading, setLoading] = useState(false);
  const [saveMsg, setSaveMsg] = useState('');

  const handleSave = async () => {
    if (!name.trim() || !description.trim() || !address.trim()) {
      setSaveMsg('Все поля обязательны для заполнения');
      return;
    }
    setLoading(true);
    setSaveMsg('');
    try {
      await api.put('/business/update', {
        id: business.id,
        name,
        description,
        addressText: address,
        latitude: business.latitude,
        longitude: business.longitude,
      });
      setSaveMsg('Изменения сохранены');
      onUpdate();
      setEditing(false);
    } catch (err) {
      setSaveMsg(err.response?.data?.message || 'Ошибка сохранения');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className={styles.card}>
      <h2 className={styles.cardTitle}>Информация о компании</h2>
      {saveMsg && (
        <div className={`${styles.message} ${saveMsg.includes('Ошибка') || saveMsg.includes('обязательны') ? styles.error : styles.success}`}>
          {saveMsg}
        </div>
      )}
      {editing ? (
        <div className={styles.form}>
          <Input label="Название" value={name} onChange={e => setName(e.target.value)} required />
          <Input label="Описание" value={description} onChange={e => setDescription(e.target.value)} required />
          <Input label="Адрес" value={address} onChange={e => setAddress(e.target.value)} required />
          <div className={styles.buttons}>
            <Button onClick={handleSave} disabled={loading}>
              {loading ? 'Сохранение...' : 'Сохранить'}
            </Button>
            <Button variant="secondary" onClick={() => setEditing(false)}>Отмена</Button>
          </div>
        </div>
      ) : (
        <div className={styles.view}>
          <div className={styles.field}><span className={styles.label}>Название</span><span className={styles.fieldValue}>{business.name}</span></div>
          <div className={styles.field}><span className={styles.label}>Описание</span><span className={styles.fieldValue}>{business.description || '—'}</span></div>
          <div className={styles.field}><span className={styles.label}>Адрес</span><span className={styles.fieldValue}>{business.addressText}</span></div>
          <div className={styles.buttonWrapper}>
            <Button onClick={() => setEditing(true)}>Редактировать</Button>
          </div>
        </div>
      )}
    </div>
  );
};

export default BusinessInfo;