'use client';

import { useState, useEffect } from 'react';
import { api } from '@/lib/api';
import RegisterModal from '@/components/RegisterModal';
import type { Class } from '@/types/index';

const dayNames = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];

export default function WeeklySchedule() {
  const [classes, setClasses] = useState<Class[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [selectedClass, setSelectedClass] = useState<Class | null>(null);

  useEffect(() => {
    const fetchClasses = async () => {
      try {
        const data = await api.getAllClasses();
        setClasses(data);
      } catch (err) {
        setError('Failed to load classes');
      } finally {
        setLoading(false);
      }
    };
    fetchClasses();
  }, []);

  const getClassesForDay = (dayOfWeek: number) => {
    return classes.filter(c => c.dayOfWeek === dayOfWeek);
  };

  const handleRegistrationSuccess = async () => {
    const data = await api.getAllClasses();
    setClasses(data);
  };

  if (loading) {
    return <div className="text-center py-8">Loading classes...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-600">{error}</div>;
  }

  return (
    <>
      <div className="mb-6">
        <h1 className="text-3xl font-bold">Weekly Schedule</h1>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-7 gap-4">
        {dayNames.map((day, dayIndex) => (
          <div key={dayIndex} className="border border-gray-300 rounded-lg p-4 bg-white">
            <h3 className="font-bold text-lg mb-4 text-center text-indigo-600 border-b pb-3">
              {day}
            </h3>
            <div className="space-y-3">
              {getClassesForDay(dayIndex).length > 0 ? (
                getClassesForDay(dayIndex).map(cls => (
                  <div
                    key={cls.id}
                    className="border border-gray-200 rounded-md p-3 bg-slate-50 hover:shadow-md transition-shadow"
                  >
                    <h4 className="font-semibold text-sm mb-1">{cls.name}</h4>
                    <p className="text-xs text-gray-600 mb-1">{cls.subject}</p>
                    <p className="text-sm font-medium text-indigo-600 mb-2">
                      {cls.timeSlot}
                    </p>
                    <p className="text-xs text-gray-600 mb-2">
                      Teacher: {cls.teacherName}
                    </p>
                    <p className="text-xs text-gray-600 mb-3">
                      Enrolled: {cls.registrations?.length ?? 0}/{cls.maxStudents}
                    </p>
                    <button
                      onClick={() => setSelectedClass(cls)}
                      className="w-full bg-indigo-600 text-white text-xs font-medium py-1 px-2 rounded hover:bg-indigo-700 transition-colors"
                    >
                      Register →
                    </button>
                  </div>
                ))
              ) : (
                <p className="text-sm text-gray-500 text-center py-2">No classes</p>
              )}
            </div>
          </div>
        ))}
      </div>

      {selectedClass && (
        <RegisterModal
          classId={selectedClass.id}
          className={selectedClass.name}
          onClose={() => setSelectedClass(null)}
          onSuccess={handleRegistrationSuccess}
        />
      )}
    </>
  );
}
