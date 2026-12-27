import { useState } from 'react'
import { Calendar, FileText, Pill, FlaskConical, CreditCard, Bell } from 'lucide-react'
import { Card, Badge, Button } from '@/components/ui'

const tabs = [
  { id: 'appointments', label: 'Appointments', icon: <Calendar size={16} /> },
  { id: 'records',      label: 'My Records',   icon: <FileText size={16} /> },
  { id: 'prescriptions',label: 'Prescriptions',icon: <Pill size={16} /> },
  { id: 'lab',          label: 'Lab Results',  icon: <FlaskConical size={16} /> },
  { id: 'billing',      label: 'Billing',      icon: <CreditCard size={16} /> },
]

export function PatientPortalPage() {
  const [activeTab, setActiveTab] = useState('appointments')

  return (
    <div className="min-h-screen bg-slate-50">
      {/* Portal header */}
      <header className="bg-navy-900 text-white px-6 py-4">
        <div className="max-w-4xl mx-auto flex items-center justify-between">
          <div>
            <div className="flex items-center gap-2">
              <div className="w-7 h-7 bg-blue-500 rounded-lg flex items-center justify-center text-xs font-bold">M</div>
              <span className="font-semibold">MediSphere Patient Portal</span>
            </div>
            <p className="text-xs text-white/60 mt-0.5">Riverside Medical Center</p>
          </div>
          <div className="flex items-center gap-3">
            <button className="relative p-1.5 text-white/70 hover:text-white">
              <Bell size={18} />
              <span className="absolute top-1 right-1 w-2 h-2 bg-blue-500 rounded-full" />
            </button>
            <div className="flex items-center gap-2">
              <div className="w-8 h-8 bg-blue-500 rounded-full flex items-center justify-center text-xs font-semibold">SJ</div>
              <span className="text-sm">Sarah Johnson</span>
            </div>
          </div>
        </div>
      </header>

      <main className="max-w-4xl mx-auto px-6 py-6 space-y-5">
        {/* Welcome */}
        <Card>
          <div className="flex items-center justify-between">
            <div>
              <h2 className="font-semibold text-slate-900">Welcome back, Sarah</h2>
              <p className="text-sm text-slate-500 mt-0.5">Your next appointment is on December 20, 2024 at 9:00 AM with Dr. Michael Chen.</p>
            </div>
            <Button size="sm">Request appointment</Button>
          </div>
        </Card>

        {/* Tabs */}
        <div className="flex gap-1 border-b border-slate-200">
          {tabs.map(tab => (
            <button key={tab.id} onClick={() => setActiveTab(tab.id)}
              className={`flex items-center gap-1.5 px-4 py-2.5 text-sm font-medium border-b-2 transition-colors ${
                activeTab === tab.id
                  ? 'border-blue-500 text-blue-600'
                  : 'border-transparent text-slate-500 hover:text-slate-700'
              }`}>
              {tab.icon}{tab.label}
            </button>
          ))}
        </div>

        {activeTab === 'appointments' && (
          <div className="space-y-3">
            {[
              { date: 'Dec 20, 2024', time: '9:00 AM', provider: 'Dr. Michael Chen', type: 'Follow-up',    status: 'Confirmed' },
              { date: 'Dec 10, 2024', time: '2:30 PM', provider: 'Dr. Michael Chen', type: 'Consultation', status: 'Completed' },
            ].map((apt, i) => (
              <Card key={i} padding="sm">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-3">
                    <div className="w-10 h-10 bg-blue-50 rounded-lg flex items-center justify-center">
                      <Calendar size={18} className="text-blue-500" />
                    </div>
                    <div>
                      <p className="text-sm font-medium text-slate-900">{apt.type} — {apt.provider}</p>
                      <p className="text-xs text-slate-500">{apt.date} at {apt.time}</p>
                    </div>
                  </div>
                  <Badge variant={apt.status === 'Completed' ? 'green' : 'navy'}>{apt.status}</Badge>
                </div>
              </Card>
            ))}
          </div>
        )}

        {activeTab !== 'appointments' && (
          <Card>
            <div className="text-center py-10 text-slate-400">
              <p className="text-sm">{tabs.find(t => t.id === activeTab)?.label} coming in Phase 5</p>
            </div>
          </Card>
        )}
      </main>
    </div>
  )
}
