import React from 'react'
import { Users, Calendar, FileText, TrendingUp, Clock, AlertCircle } from 'lucide-react'
import { Card, CardHeader, Badge, Button } from '@/components/ui'
import { useAuth } from '@/lib/AuthContext'

const stats = [
  { label: 'Total Patients',      value: '2,847', change: '+12%', icon: <Users size={20} className="text-blue-500" />,    bg: 'bg-blue-50' },
  { label: 'Appointments Today',  value: '43',    change: '+3',   icon: <Calendar size={20} className="text-purple-500" />, bg: 'bg-purple-50' },
  { label: 'Open Encounters',     value: '8',     change: '-2',   icon: <FileText size={20} className="text-orange-500" />, bg: 'bg-orange-50' },
  { label: 'Revenue This Month',  value: '$48.2k', change: '+8%', icon: <TrendingUp size={20} className="text-green-500" />, bg: 'bg-green-50' },
]

const recentAppointments = [
  { id: '1', patient: 'Sarah Johnson',   provider: 'Dr. Michael Chen',  time: '09:00 AM', status: 'Arrived',   type: 'Follow-up' },
  { id: '2', patient: 'Robert Williams', provider: 'Dr. Emily Parker',  time: '09:30 AM', status: 'Scheduled', type: 'New Patient' },
  { id: '3', patient: 'Maria Garcia',    provider: 'Dr. Michael Chen',  time: '10:00 AM', status: 'InProgress', type: 'Consultation' },
  { id: '4', patient: 'James Anderson',  provider: 'Dr. Lisa Wang',     time: '10:30 AM', status: 'Scheduled', type: 'Lab Review' },
  { id: '5', patient: 'Emma Thompson',   provider: 'Dr. Emily Parker',  time: '11:00 AM', status: 'Confirmed', type: 'Follow-up' },
]

const statusBadge: Record<string, React.ReactNode> = {
  Scheduled:  <Badge variant="blue">Scheduled</Badge>,
  Confirmed:  <Badge variant="navy">Confirmed</Badge>,
  Arrived:    <Badge variant="yellow">Arrived</Badge>,
  InProgress: <Badge variant="purple">In Progress</Badge>,
  Completed:  <Badge variant="green">Completed</Badge>,
  Cancelled:  <Badge variant="red">Cancelled</Badge>,
}

const pendingAlerts = [
  { text: '3 lab results awaiting verification', type: 'warning' },
  { text: '2 prescriptions need pharmacist review', type: 'info' },
  { text: '5 invoices overdue', type: 'danger' },
]

export function DashboardPage() {
  const { user } = useAuth()
  const greeting = getGreeting()
  const displayName = user ? `${user.firstName} ${user.lastName}` : ''
  const today = new Date().toLocaleDateString('en-US', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' })
  return (
    <div className="space-y-6">
      {/* Page header */}
      <div className="flex items-start justify-between">
        <div>
          <h1 className="text-xl font-semibold text-slate-900">{greeting}, {displayName}</h1>
          <p className="text-sm text-slate-500 mt-0.5">{today} · Riverside Medical Center</p>
        </div>
        <Button size="sm" leftIcon={<Calendar size={15} />}>
          New appointment
        </Button>
      </div>

      {/* Stats row */}
      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
        {stats.map(stat => (
          <Card key={stat.label} padding="md">
            <div className="flex items-center justify-between mb-3">
              <div className={`w-10 h-10 rounded-lg flex items-center justify-center ${stat.bg}`}>
                {stat.icon}
              </div>
              <span className="text-xs font-medium text-green-600">{stat.change}</span>
            </div>
            <div className="text-2xl font-bold text-slate-900">{stat.value}</div>
            <div className="text-xs text-slate-500 mt-0.5">{stat.label}</div>
          </Card>
        ))}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Today's appointments */}
        <div className="lg:col-span-2">
          <Card padding="none">
            <CardHeader
              title="Today's Appointments"
              subtitle="43 total · 12 remaining"
              action={<Button variant="ghost" size="sm">View all</Button>}
              className="px-6 pt-5 pb-0"
            />
            <div className="mt-3">
              <table className="w-full text-sm">
                <thead>
                  <tr className="border-b border-slate-100">
                    <th className="px-6 py-2.5 text-left text-xs font-semibold text-slate-500 uppercase">Time</th>
                    <th className="px-4 py-2.5 text-left text-xs font-semibold text-slate-500 uppercase">Patient</th>
                    <th className="px-4 py-2.5 text-left text-xs font-semibold text-slate-500 uppercase hidden md:table-cell">Provider</th>
                    <th className="px-4 py-2.5 text-left text-xs font-semibold text-slate-500 uppercase">Status</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-50">
                  {recentAppointments.map(apt => (
                    <tr key={apt.id} className="hover:bg-slate-50 transition-colors cursor-pointer">
                      <td className="px-6 py-3">
                        <div className="flex items-center gap-1.5 text-slate-600">
                          <Clock size={13} className="text-slate-400" />
                          {apt.time}
                        </div>
                      </td>
                      <td className="px-4 py-3">
                        <div className="font-medium text-slate-900 text-sm">{apt.patient}</div>
                        <div className="text-xs text-slate-400">{apt.type}</div>
                      </td>
                      <td className="px-4 py-3 text-slate-600 hidden md:table-cell">{apt.provider}</td>
                      <td className="px-4 py-3">{statusBadge[apt.status]}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </Card>
        </div>

        {/* Right column */}
        <div className="space-y-4">
          {/* Alerts */}
          <Card>
            <CardHeader title="Pending Actions" />
            <div className="space-y-2.5">
              {pendingAlerts.map((alert, i) => (
                <div key={i} className={`flex items-start gap-2.5 p-2.5 rounded-lg text-sm ${
                  alert.type === 'warning' ? 'bg-yellow-50 text-yellow-800' :
                  alert.type === 'danger'  ? 'bg-red-50 text-red-800' :
                  'bg-blue-50 text-blue-800'
                }`}>
                  <AlertCircle size={15} className="mt-0.5 shrink-0" />
                  {alert.text}
                </div>
              ))}
            </div>
          </Card>

          {/* Quick links */}
          <Card>
            <CardHeader title="Quick Actions" />
            <div className="grid grid-cols-2 gap-2">
              {[
                { label: 'Register patient', to: '/patients/new' },
                { label: 'Book appointment', to: '/appointments/new' },
                { label: 'New encounter',    to: '/clinical/new' },
                { label: 'Lab order',        to: '/laboratory/new' },
              ].map(action => (
                <button key={action.label}
                  className="p-2.5 text-xs font-medium text-slate-700 bg-slate-50 hover:bg-slate-100 rounded-lg text-center transition-colors border border-slate-200">
                  {action.label}
                </button>
              ))}
            </div>
          </Card>
        </div>
      </div>
    </div>
  )
}

function getGreeting(): string {
  const hour = new Date().getHours()
  if (hour < 12) return 'Good morning'
  if (hour < 17) return 'Good afternoon'
  return 'Good evening'
}
