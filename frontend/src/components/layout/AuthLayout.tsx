import { Outlet } from 'react-router-dom'

export function AuthLayout() {
  return (
    <div className="min-h-screen bg-gradient-to-br from-navy-900 via-navy-800 to-blue-800 flex items-center justify-center p-4">
      <div className="w-full max-w-md">
        {/* Logo */}
        <div className="flex items-center justify-center gap-3 mb-8">
          <div className="w-10 h-10 bg-blue-500 rounded-xl flex items-center justify-center shadow-lg">
            <span className="text-white font-bold text-lg">M</span>
          </div>
          <div>
            <span className="text-white font-semibold text-xl">MediSphere</span>
            <p className="text-white/60 text-xs">Healthcare Platform</p>
          </div>
        </div>
        {/* Card */}
        <div className="bg-white rounded-card shadow-modal p-8">
          <Outlet />
        </div>
        <p className="text-center text-white/40 text-xs mt-6">
          © 2024 MediSphere · HIPAA-ready architecture
        </p>
      </div>
    </div>
  )
}
