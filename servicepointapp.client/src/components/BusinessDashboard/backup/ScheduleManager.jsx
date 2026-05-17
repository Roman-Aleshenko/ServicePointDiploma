import { useState, useEffect } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import styles from './ScheduleManager.module.css';

const DAYS = ['Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб', 'Вс'];

const ScheduleManager = ({ businessId }) => {
  const [employees, setEmployees] = useState([]);
  const [selectedEmp, setSelectedEmp] = useState('');
  const [schedule, setSchedule] = useState([]);
  const [editDay, setEditDay] = useState(null);
  const [start, setStart] = useState('09:00');
  const [end, setEnd] = useState('18:00');
  const [loading, setLoading] = useState(false);
  const [saveError, setSaveError] = useState('');


  const fetchEmployees = async () => {
    try {
      const { data } = await api.get(`/business/${businessId}/performers`);
      setEmployees(data);
    } catch {
      // ignore
    }
  };

  const fetchSchedule = async (empId) => {
    try {
      const { data } = await api.get(`/business/${businessId}/performers/${empId}/schedule`);
      setSchedule(data);
    } catch { setSchedule([]); }
  };

  useEffect(() => { fetchEmployees(); }, [businessId]);
  useEffect(() => {
    if (selectedEmp) fetchSchedule(selectedEmp);
    else setSchedule([]);
  }, [selectedEmp]);

  const saveDay = async () => {
  if (!selectedEmp || editDay === null) return;
  setLoading(true);
  setSaveError('');
  try {
    await api.put(`/business/${businessId}/performers/${selectedEmp}/schedule`, {
      dayOfWeek: editDay, startTime: start, endTime: end,
    });
    fetchSchedule(selectedEmp);
    setEditDay(null);
  } catch (err) {
    setSaveError(err.response?.data?.message || 'Ошибка сохранения');
  } finally { setLoading(false); }
};



  const deleteDay = async (scheduleId) => {
    if (!confirm('Удалить этот день?')) return;
    await api.delete(`/business/${businessId}/performers/${selectedEmp}/schedule/${scheduleId}`);
    fetchSchedule(selectedEmp);
  };

  const getScheduleForDay = (dayIndex) => schedule.find(s => s.dayOfWeek === dayIndex);

  return (
    <div className={styles.card}>
      <h2 className={styles.cardTitle}>График работы</h2>
      <select className={styles.select} value={selectedEmp} onChange={e => setSelectedEmp(e.target.value)}>
        <option value="">Выберите сотрудника</option>
        {employees.map(emp => (
          <option key={emp.id} value={emp.id}>{emp.userName || emp.email}</option>
        ))}
      </select>
      {selectedEmp && (
        <div className={styles.scheduleGrid}>
          {DAYS.map((day, idx) => {
            const daySchedule = getScheduleForDay(idx);
            return (
              <div key={idx} className={styles.scheduleCard}>
                <strong className={styles.dayName}>{day}</strong>
                {daySchedule ? (
                  <div className={styles.timeSlot}>
                    {daySchedule.startTime?.substring(0,5)} – {daySchedule.endTime?.substring(0,5)}
                    <button className={styles.deleteBtn} onClick={() => deleteDay(daySchedule.id)}>✕</button>
                  </div>
                ) : (
                  <span className={styles.dayOff}>Выходной</span>
                )}
                <button className={styles.editBtn} onClick={() => { setEditDay(idx); setStart('09:00'); setEnd('18:00'); }}>+</button>
              </div>
            );
          })}
        </div>
      )}
     {editDay !== null && (
      <div className={styles.editForm}>
        <h3>Редактирование: {DAYS[editDay]}</h3>
        <input type="time" value={start} onChange={e => setStart(e.target.value)} />
        <input type="time" value={end} onChange={e => setEnd(e.target.value)} />
        {saveError && <div className={styles.error}>{saveError}</div>}
        <Button onClick={saveDay} disabled={loading}>Сохранить</Button>
        <Button variant="secondary" onClick={() => setEditDay(null)}>Отмена</Button>
      </div>
    )}
    </div>
  );
};

export default ScheduleManager;