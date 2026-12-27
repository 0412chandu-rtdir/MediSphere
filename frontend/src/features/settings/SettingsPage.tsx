import { useState } from 'react'
import { Building2, Users, MapPin, Shield, Bell } from 'lucide-react'
import { Card, CardHeader, Button, Input } from '@/components/ui'

const tabs = [
  { id: 'org',     label: 'Organization',   icon: <Building2 size={15} /> },
  { id: 'users',   label: 'Users & Roles',  icon: <Users size={15} /> },
  { id: 'locations',label: 'Locations',     icon: <MapPin size={15} /> },
  { id: 'security',label: 'Security',       icon: <Shield size={15} /> },
  { id: 'notifs',  label: 'Notifications',  icon: <Bell size={15} /> },
]

export function SettingsPage() {
  const [activeTab, setActiveTab] = useState('org')

  return (
    <div className="max-w-4xl mx-auto space-y-5">
      <h1 className="text-xl font-semibold text-slate-900">Settings</h1>

      <div className="flex gap-6">
        {/* Sidebar tabs */}
        <div className="w-48 shrink-0">
          <nav className="space-y-0.5">
            {tabs.map(tab => (
              <button key={tab.id} onClick={() => setActiveTab(tab.id)}
                className={`flex items-center gap-2.5 w-full px-3 py-2 rounded-lg text-sm font-medium text-left transition-colors ${
                  activeTab === tab.id
                    ? 'bg-blue-50 text-blue-700'
                    : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
                }`}>
                {tab.icon}{tab.label}
              </button>
            ))}
          </nav>
        </div>

        {/* Content */}
        <div className="flex-1">
          {activeTab === 'org' && (
            <Card>
              <CardHeader title="Organization Profile" />
              <div className="space-y-4">
                <Input label="Organization name" defaultValue="Riverside Medical Center" />
                <Input label="National Provider Identifier (NPI)" defaultValue="1234567890" />
                <div className="grid grid-cols-2 gap-4">
                  <Input label="City" defaultValue="Springfield" />
                  <Input label="State" defaultValue="IL" />
                </div>
                <Input label="Website" defaultValue="https://riverside-medical.example.com" />
              </div>
              <div className="mt-5 flex justify-end">
                <Button>Save changes</Button>
              </div>
            </Card>
          )}
          {activeTab !== 'org' && (
            <Card>
              <div className="text-center py-10 text-slate-400">
                <p className="text-sm">{tabs.find(t => t.id === activeTab)?.label} settings</p>
                <p className="text-xs mt-1">Available in Phase 2</p>
              </div>
            </Card>
          )}
        </div>
      </div>
    </div>
  )
}
