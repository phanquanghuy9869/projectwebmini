import Link from 'next/link';

export default function Home() {
  return (
    <div className="text-center py-12">
      <h1 className="text-4xl font-bold mb-6">Welcome to Mini LMS</h1>
      <p className="text-lg text-gray-600 mb-8">
        Manage parents, students, and class registrations
      </p>
      <div className="flex gap-4 justify-center">
        <Link
          href="/parents"
          className="bg-indigo-600 text-white px-6 py-3 rounded-lg hover:bg-indigo-700"
        >
          Manage Parents
        </Link>
        <Link
          href="/students"
          className="bg-indigo-600 text-white px-6 py-3 rounded-lg hover:bg-indigo-700"
        >
          Manage Students
        </Link>
        <Link
          href="/classes"
          className="bg-indigo-600 text-white px-6 py-3 rounded-lg hover:bg-indigo-700"
        >
          View Classes
        </Link>
      </div>
    </div>
  );
}
