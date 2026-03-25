'use client';

import { useState } from 'react';
import { api } from '@/lib/api';

export default function StudentForm() {
  const [name, setName] = useState('');
  const [dob, setDob] = useState('');
  const [gender, setGender] = useState('Male');
  const [currentGrade, setCurrentGrade] = useState('');
  const [parentId, setParentId] = useState('');
  const [loading, setLoading] = useState(false);
  const [success, setSuccess] = useState<number | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [parentVerifying, setParentVerifying] = useState(false);
  const [parentValid, setParentValid] = useState<boolean | null>(null);

  const handleVerifyParent = async () => {
    if (!parentId) return;
    setParentVerifying(true);
    try {
      await api.getParent(parseInt(parentId));
      setParentValid(true);
    } catch (err) {
      setParentValid(false);
    } finally {
      setParentVerifying(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    setSuccess(null);

    try {
      const res = await api.createStudent({
        name,
        dob,
        gender,
        currentGrade,
        parentId: parseInt(parentId),
      });

      if (!res.ok) {
        const err = await res.json();
        setError(err.message ?? 'Failed to create student');
        setLoading(false);
        return;
      }

      const data = await res.json();
      setSuccess(data.id);
      setName('');
      setDob('');
      setGender('Male');
      setCurrentGrade('');
      setParentId('');
      setParentValid(null);
    } catch (err) {
      setError('An error occurred');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="max-w-md mx-auto bg-white rounded-lg shadow-md p-6">
      <h1 className="text-2xl font-bold mb-6">Create Student</h1>

      {success && (
        <div className="mb-4 p-4 bg-green-100 text-green-700 rounded-md">
          Student created successfully! ID: {success}
        </div>
      )}

      {error && (
        <div className="mb-4 p-4 bg-red-100 text-red-700 rounded-md">
          {error}
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-4">
        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Name *
          </label>
          <input
            type="text"
            required
            value={name}
            onChange={e => setName(e.target.value)}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Date of Birth *
          </label>
          <input
            type="date"
            required
            value={dob}
            onChange={e => setDob(e.target.value)}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Gender
          </label>
          <select
            value={gender}
            onChange={e => setGender(e.target.value)}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500"
          >
            <option value="Male">Male</option>
            <option value="Female">Female</option>
            <option value="Other">Other</option>
          </select>
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Current Grade *
          </label>
          <input
            type="text"
            required
            placeholder="e.g. Grade 5"
            value={currentGrade}
            onChange={e => setCurrentGrade(e.target.value)}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Parent ID *
          </label>
          <div className="flex gap-2">
            <input
              type="number"
              required
              value={parentId}
              onChange={e => {
                setParentId(e.target.value);
                setParentValid(null);
              }}
              className={`flex-1 px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500 ${
                parentValid === false ? 'border-red-500' : 'border-gray-300'
              }`}
            />
            <button
              type="button"
              onClick={handleVerifyParent}
              disabled={!parentId || parentVerifying}
              className="bg-gray-500 text-white px-3 py-2 rounded-md hover:bg-gray-600 disabled:bg-gray-400"
            >
              {parentVerifying ? 'Checking...' : 'Verify'}
            </button>
          </div>
          {parentValid === true && (
            <p className="text-sm text-green-600 mt-1">Parent found ✓</p>
          )}
          {parentValid === false && (
            <p className="text-sm text-red-600 mt-1">Parent not found</p>
          )}
        </div>

        <button
          type="submit"
          disabled={loading}
          className="w-full bg-indigo-600 text-white font-medium py-2 px-4 rounded-md hover:bg-indigo-700 disabled:bg-gray-400 disabled:cursor-not-allowed transition-colors"
        >
          {loading ? 'Creating...' : 'Create Student'}
        </button>
      </form>
    </div>
  );
}
