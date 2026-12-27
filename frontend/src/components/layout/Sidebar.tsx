import React, { useState } from 'react'
import { NavLink, useNavigate } from 'react-router-dom'
import { clsx } from 'clsx'
import {
  LayoutDashboard, Users, UserCog, Calendar, FileText,
  Pill, FlaskConical, CreditCard, Bell, Settings,
  ChevronLeft, ChevronRight, LogOut, Building2,
} from 'lucide-react'

interface NavItem {
  label: string
  to: string
  icon: React.ReactNode
  group?: string
}

const navItems: NavItem[] = [
  { label: 'Dashboard',       to: '/dashboard',     icon: <LayoutDashboard size={18} />, group: 'Main' },
  { label: 'Patients',        to: '/patients',      icon: <Users size={18} />,           group: 'Clinical' },
  { label: 'Providers',       to: '/providers',     icon: <UserCog size={18} />,         group: 'Clinical' },
  { label: 'Appointments',    to: '/appointments',  icon: <Calendar size={18} />,        group: 'Clinical' },
  { label: 'Clinical Records',to: '/clinical',      icon: <FileText size={18} />,        group: 'Clinical' },
  { label: 'Prescriptions',   to: '/prescriptions', icon: <Pill size={18} />,            group: 'Clinical' },
  { label: 'Laboratory',      to: '/laboratory',    icon: <FlaskConical size={18} />,    group: 'Clinical' },
  { label: 'Billing',         to: '/billing',       icon: <CreditCard size={18} />,      group: 'Finance' },
  { label: 'Notifications',   to: '/notifications', icon: <Bell size={18} />,            group: 'System' },
  { label: 'Settings',        to: '/settings',      icon: <Settings size={18} />,        group: 'System' },
]

export function Sidebar() {
  const [collapsed, setCollapsed] = useState(false)
  const navigate = useNavigate()

  const groups = Array.from(new Set(navItems.map(i => i.group)))

  return (
    <aside className={clsx(
      'flex flex-col bg-navy-900 text-white transition-all duration-300 ease-in-out shrink-0',
      collapsed ? 'w-16' : 'w-60',
    )}>
      {/* Logo */}
      <div className="flex items-center px-4 h-16 border-b border-white/10">
        <div className="flex items-center gap-2.5 overflow-hidden">
          <div className="shrink-0 w-8 h-8 bg-blue-500 rounded-lg flex items-center justify-center">
            <span className="text-white font-bold text-sm">M</span>
          </div>
          {!collapsed && (
            <div>
              <span className="font-semibold text-white text-sm">MediSphere</span>
              <p className="text-xs text-white/50 leading-none mt-0.5">Healthcare Platform</p>
            </div>
          )}
        </div>
      </div>

      {/* Navigation */}
      <nav className="flex-1 overflow-y-auto py-4 px-2 space-y-5">
        {groups.map(group => (
          <div key={group}>
            {!collapsed && (
              <p className="text-xs font-semibold text-white/40 uppercase tracking-wider px-2 mb-1">
                {group}
              </p>
            )}
            <div className="space-y-0.5">
              {navItems.filter(i => i.group === group).map(item => (
                <NavLink
                  key={item.to}
                  to={item.to}
                  className={({ isActive }) => clsx(
                    'flex items-center gap-3 px-2 py-2 rounded-lg text-sm font-medium transition-colors',
                    isActive
                      ? 'bg-blue-500/20 text-blue-300'
                      : 'text-white/70 hover:bg-white/10 hover:text-white',
                    collapsed && 'justify-center',
                  )}
                  title={collapsed ? item.label : undefined}
                >
                  <span className="shrink-0">{item.icon}</span>
                  {!collapsed && <span>{item.label}</span>}
                </NavLink>
              ))}
            </div>
          </div>
        ))}
      </nav>

      {/* Bottom */}
      <div className="border-t border-white/10 p-2 space-y-1">
        <button
          onClick={() => navigate('/portal')}
          className={clsx(
            'flex items-center gap-3 px-2 py-2 rounded-lg text-sm font-medium w-full',
            'text-white/70 hover:bg-white/10 hover:text-white transition-colors',
            collapsed && 'justify-center',
          )}
          title={collapsed ? 'Patient Portal' : undefined}
        >
          <Building2 size={18} className="shrink-0" />
          {!collapsed && <span>Patient Portal</span>}
        </button>
        <button
          onClick={() => navigate('/login')}
          className={clsx(
            'flex items-center gap-3 px-2 py-2 rounded-lg text-sm font-medium w-full',
            'text-white/70 hover:bg-red-500/20 hover:text-red-300 transition-colors',
            collapsed && 'justify-center',
          )}
          title={collapsed ? 'Sign out' : undefined}
        >
          <LogOut size={18} className="shrink-0" />
          {!collapsed && <span>Sign out</span>}
        </button>

        {/* Collapse toggle */}
        <button
          onClick={() => setCollapsed(c => !c)}
          className="flex items-center justify-center w-full p-2 rounded-lg text-white/40 hover:text-white hover:bg-white/10 transition-colors mt-1"
        >
          {collapsed ? <ChevronRight size={16} /> : <ChevronLeft size={16} />}
        </button>
      </div>
    </aside>
  )
}
