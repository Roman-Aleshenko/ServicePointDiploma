import { useState, useEffect } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import styles from './EmployeeList.module.css';

const EmployeeList = ({ businessId }) => {
  const [employees, setEmployees] = useState([]);
  const [errorMsg, setErrorMsg] = useState('');

  const fetchEmployees = async () => {
    try {
      const { data } = await api.get(`/business/${businessId}/performers`);
      setEmployees(data);
      setErrorMsg('');
    } catch {
      setErrorMsg('Не удалось загрузить сотрудников');
    }
  };

  useEffect(() => { fetchEmployees(); }, [businessId]);

  const removePerformer = async (performerId) => {
    if (!window.confirm('Удалить сотрудника?')) return;
    try {
      await api.delete(`/business/${businessId}/performers/${performerId}`);
      fetchEmployees();
    } catch { setErrorMsg('Ошибка удаления'); }
  };

  return (
    <div className={styles.card}>
      <h2 className={styles.cardTitle}>Сотрудники</h2>
      {errorMsg && <div className={styles.error}>{errorMsg}</div>}
      <ul className={styles.list}>
        {employees.map(emp => (
          <li key={emp.id} className={styles.item}>
            <span>{emp.name || `Сотрудник ${emp.id}`} (ID: {emp.id})</span>
            <Button variant="secondary" onClick={() => removePerformer(emp.id)}>✕</Button>
          </li>
        ))}
        {employees.length === 0 && <li className={styles.empty}>Нет сотрудников</li>}
      </ul>
    </div>
  );
};

export default EmployeeList;