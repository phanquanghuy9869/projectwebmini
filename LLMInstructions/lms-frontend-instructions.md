# Build Instruction: Mini LMS – Frontend (Next.js)

## Overview

Build a simple but well-structured frontend for the Mini LMS API using **Next.js 14 (App Router)** with **TypeScript** and **Tailwind CSS**. The UI must cover 3 core workflows: managing Parents & Students, viewing the weekly class schedule, and registering a student into a class.

---

## Tech Stack

- **Framework**: Next.js 14 (App Router)
- **Language**: TypeScript
- **Styling**: Tailwind CSS
- **HTTP Client**: `fetch` (native) or `axios`
- **State**: React `useState` / `useEffect` (no external state lib needed)
- **Forms**: React controlled components (no form library needed)

---

## Project Structure

```
lms-frontend/
├── app/
│   ├── layout.tsx              # Root layout with nav
│   ├── page.tsx                # Dashboard / home redirect
│   ├── parents/
│   │   └── page.tsx            # Create Parent form
│   ├── students/
│   │   └── page.tsx            # Create Student form
│   └── classes/
│       └── page.tsx            # Weekly schedule + register modal
├── components/
│   ├── NavBar.tsx
│   ├── ParentForm.tsx
│   ├── StudentForm.tsx
│   ├── WeeklySchedule.tsx      # 7-day grid table
│   └── RegisterModal.tsx       # Register student into a class
├── lib/
│   └── api.ts                  # Centralized API client
├── types/
│   └── index.ts                # Shared TypeScript interfaces
├── public/
├── tailwind.config.ts
├── next.config.ts
└── .env.local
```

---

## Environment Config (`.env.local`)

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5000
```

---

## TypeScript Types (`types/index.ts`)

```ts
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
```

---

## API Client (`lib/api.ts`)

```ts
const BASE = process.env.NEXT_PUBLIC_API_BASE_URL;

export const api = {
  // Parents
  createParent: (body: Omit<Parent, 'id'>) =>
    fetch(`${BASE}/api/parents`, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }),

  getParent: (id: number) =>
    fetch(`${BASE}/api/parents/${id}`).then(r => r.json()),

  // Students
  createStudent: (body: Omit<Student, 'id' | 'parent'>) =>
    fetch(`${BASE}/api/students`, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }),

  getStudent: (id: number) =>
    fetch(`${BASE}/api/students/${id}`).then(r => r.json()),

  // Classes
  createClass: (body: Omit<Class, 'id'>) =>
    fetch(`${BASE}/api/classes`, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }),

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
```

---

## Pages & Components

### 1. Root Layout (`app/layout.tsx`)

Render a persistent `<NavBar>` with links to `/parents`, `/students`, `/classes`.

### 2. NavBar (`components/NavBar.tsx`)

```tsx
// Links: "Parents" | "Students" | "Classes"
// Use Next.js <Link> with active state highlighting via usePathname()
```

---

### 3. Create Parent (`app/parents/page.tsx` + `components/ParentForm.tsx`)

**Fields:**
- `name` (text, required)
- `phone` (text, required)
- `email` (email, required)

**Behavior:**
- On submit: call `api.createParent()`
- Show success message with the returned parent ID
- Show error message if API returns non-2xx

```tsx
// Controlled form using useState for each field
// Submit button disabled while loading
// Display inline success/error feedback
```

---

### 4. Create Student (`app/students/page.tsx` + `components/StudentForm.tsx`)

**Fields:**
- `name` (text, required)
- `dob` (date picker, required)
- `gender` (select: Male / Female / Other)
- `currentGrade` (text, e.g. "Grade 5")
- `parentId` (number input, required)

**Behavior:**
- On submit: call `api.createStudent()`
- Show success/error feedback

> **Optional UX**: Add a small "Look up Parent" inline that calls `api.getParent(id)` to verify the parent exists before submitting.

---

### 5. Weekly Schedule (`app/classes/page.tsx` + `components/WeeklySchedule.tsx`)

**Layout: 7-column grid table**

| Mon | Tue | Wed | Thu | Fri | Sat | Sun |
|-----|-----|-----|-----|-----|-----|-----|
| class card | ... | | | | | |

**Data fetching:**
- On mount: call `api.getAllClasses()` (no day filter — fetch all, group client-side)
- Group classes by `dayOfWeek` (0–6)

**Class Card (per cell):**
```
[Class Name]
[Subject]
[Time Slot]       ← bold
[Teacher Name]
[Enrolled/Max]
[Register →]      ← button that opens RegisterModal
```

**Behavior:**
- Each "Register" button opens `<RegisterModal>` pre-filled with the selected `classId`

---

### 6. Register Modal (`components/RegisterModal.tsx`)

**Props:**
```ts
interface Props {
  classId: number;
  className: string;
  onClose: () => void;
  onSuccess: () => void;
}
```

**Fields:**
- `studentId` (number input)

**Behavior:**
- On submit: call `api.registerStudent(classId, studentId)`
- On success: show confirmation, call `onSuccess()` to refresh the schedule
- On error (400): display the API error message (e.g., "Class is full", "Schedule conflict", "No active subscription")
- Modal dismissible via Escape key or backdrop click

---

## UI Design Guidelines

- **Theme**: Clean, light background (`slate-50`), dark text, accent color `indigo-600`
- **Typography**: Use `font-sans` (Tailwind default); headings bold and clearly hierarchical
- **Forms**: Consistent `label → input` layout, full-width inputs, clear validation states (red border on error)
- **Table**: Sticky day-of-week header row, alternating column shading, cards use `rounded-lg shadow-sm border`
- **Buttons**: Primary = `bg-indigo-600 text-white hover:bg-indigo-700`, Danger = `bg-red-500`
- **Loading states**: Disable buttons + show "Loading…" text during API calls
- **Error handling**: Always surface API error messages to the user — never silently fail

---

## Error Handling Pattern

```ts
const res = await api.registerStudent(classId, studentId);
if (!res.ok) {
  const err = await res.json();
  setError(err.message ?? 'Registration failed');
  return;
}
setSuccess(true);
```

---

## Bootstrap Commands

```bash
npx create-next-app@latest lms-frontend \
  --typescript --tailwind --eslint --app --src-dir=false --import-alias="@/*"

cd lms-frontend
npm run dev
```

---

## CORS Note

Ensure the ASP.NET Core API allows the frontend origin. In `Program.cs`:

```csharp
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod()));

app.UseCors();
```

---

## Notes

- Keep all API calls in `lib/api.ts` — no inline `fetch` in components
- The weekly schedule groups all classes client-side; no need for 7 separate API calls
- `RegisterModal` must display the raw error message from the API (the backend returns descriptive 400 messages)
- Do not use any external form libraries (react-hook-form, formik) — plain `useState` is sufficient for this scope
