import type { Parent, Student, Class, ClassRegistration } from '@/types/index';

const BASE = process.env.NEXT_PUBLIC_API_BASE_URL;

export const api = {
  // Parents
  createParent: (body: Omit<Parent, 'id'>) =>
    fetch(`${BASE}/api/parents`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    }),

  getParent: (id: number): Promise<Parent> =>
    fetch(`${BASE}/api/parents/${id}`).then(r => r.json()),

  // Students
  createStudent: (body: Omit<Student, 'id' | 'parent'>) =>
    fetch(`${BASE}/api/students`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    }),

  getStudent: (id: number): Promise<Student> =>
    fetch(`${BASE}/api/students/${id}`).then(r => r.json()),

  // Classes
  createClass: (body: Omit<Class, 'id'>) =>
    fetch(`${BASE}/api/classes`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    }),

  getClassesByDay: (day: number): Promise<Class[]> =>
    fetch(`${BASE}/api/classes?day=${day}`).then(r => r.json()),

  getAllClasses: (): Promise<Class[]> =>
    fetch(`${BASE}/api/classes`).then(r => r.json()),

  // Registrations
  registerStudent: (classId: number, studentId: number) =>
    fetch(`${BASE}/api/classes/${classId}/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ studentId }),
    }),

  cancelRegistration: (registrationId: number) =>
    fetch(`${BASE}/api/registrations/${registrationId}`, { method: 'DELETE' }),
};
