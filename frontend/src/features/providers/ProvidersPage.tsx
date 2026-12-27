import { UserCog } from 'lucide-react'
import { Card, Badge, Button } from '@/components/ui'

const providers = [
  { id: '1', name: 'Dr. Michael Chen',  specialty: 'Internal Medicine', npi: '1234567890', status: 'Active', patients: 312 },
  { id: '2', name: 'Dr. Emily Parker',  specialty: 'Family Medicine',   npi: '0987654321', status: 'Active', patients: 274 },
  { id: '3', name: 'Dr. Lisa Wang',     specialty: 'Cardiology',        npi: '1122334455', status: 'Active', patients: 198 },
  { id: '4', name: 'Dr. James Rivera',  specialty: 'Orthopedics',       npi: '5544332211', status: 'Active', patients: 156 },
]

export function ProvidersPage() {
  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Providers</h1>
          <p className="text-sm text-slate-500 mt-0.5">4 active providers at this location</p>
        </div>
        <Button>Add provider</Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {providers.map(p => (
          <Card key={p.id} className="hover:shadow-card-hover transition-shadow cursor-pointer">
            <div className="flex items-start gap-4">
              <div className="w-12 h-12 bg-blue-500 rounded-full flex items-center justify-center text-white font-semibold text-sm shrink-0">
                {p.name.split(' ').slice(1).map(n => n[0]).join('')}
              </div>
              <div className="flex-1 min-w-0">
                <div className="flex items-center gap-2">
                  <h3 className="font-semibold text-slate-900 text-sm">{p.name}</h3>
                  <Badge variant="green">{p.status}</Badge>
                </div>
                <p className="text-xs text-slate-500 mt-0.5">{p.specialty}</p>
                <p className="text-xs text-slate-400 mt-0.5 font-mono">NPI: {p.npi}</p>
                <div className="flex items-center gap-1.5 mt-2">
                  <UserCog size={12} className="text-slate-400" />
                  <span className="text-xs text-slate-500">{p.patients} patients</span>
                </div>
              </div>
              <Button variant="ghost" size="sm">View</Button>
            </div>
          </Card>
        ))}
      </div>
    </div>
  )
}
