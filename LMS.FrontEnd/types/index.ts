export interface Parent {
  id: number;
  name: string;
  phone: string;
  email: string;
}

export interface Student {
  id: number;
  name: string;
  dob: string;         // ISO date string
  gender: string;
  currentGrade: string;
  parentId: number;
  parent?: Parent;
}

export interface Class {
  id: number;
  name: string;
  subject: string;
  dayOfWeek: number;   // 0=Sunday … 6=Saturday
  timeSlot: string;    // e.g. "08:00-09:30"
  teacherName: string;
  maxStudents: number;
  registrations?: ClassRegistration[];
}

export interface ClassRegistration {
  id: number;
  classId: number;
  studentId: number;
}

export interface Subscription {
  id: number;
  studentId: number;
  packageName: string;
  startDate: string;
  endDate: string;
  totalSessions: number;
  usedSessions: number;
  remainingSession: number;
}
