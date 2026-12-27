import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { AppLayout }   from '@/components/layout/AppLayout'
import { AuthLayout }  from '@/components/layout/AuthLayout'
import { ProtectedRoute, PublicRoute } from '@/components/auth/ProtectedRoute'

// Auth
import { LoginPage }          from '@/features/auth/LoginPage'
import { ForgotPasswordPage } from '@/features/auth/ForgotPasswordPage'

// App screens
import { DashboardPage }             from '@/features/dashboard/DashboardPage'
import { PatientsPage }              from '@/features/patients/PatientsPage'
import { PatientRegistrationPage }   from '@/features/patients/PatientRegistrationPage'
import { PatientProfilePage }        from '@/features/patients/PatientProfilePage'
import { ProvidersPage }             from '@/features/providers/ProvidersPage'
import { AppointmentsPage }          from '@/features/appointments/AppointmentsPage'
import { AppointmentBookingPage }    from '@/features/appointments/AppointmentBookingPage'
import { ClinicalEncounterPage }     from '@/features/clinical/ClinicalEncounterPage'
import { PrescriptionsPage }         from '@/features/prescriptions/PrescriptionsPage'
import { LaboratoryPage }            from '@/features/laboratory/LaboratoryPage'
import { BillingPage }               from '@/features/billing/BillingPage'
import { NotificationsPage }         from '@/features/notifications/NotificationsPage'
import { SettingsPage }              from '@/features/settings/SettingsPage'
import { PatientPortalPage }         from '@/features/portal/PatientPortalPage'

function ComingSoon({ title }: { title: string }) {
  return (
    <div className="flex items-center justify-center h-64">
      <div className="text-center text-slate-400">
        <div className="text-4xl mb-3">🚧</div>
        <p className="text-sm font-medium">{title}</p>
        <p className="text-xs mt-1">Coming in a later phase</p>
      </div>
    </div>
  )
}

export function AppRouter() {
  return (
    <BrowserRouter>
      <Routes>

        {/* ── Public-only routes (redirect to /dashboard if already logged in) */}
        <Route element={<PublicRoute />}>
          <Route element={<AuthLayout />}>
            <Route path="/login"           element={<LoginPage />} />
            <Route path="/forgot-password" element={<ForgotPasswordPage />} />
            <Route path="/onboarding"      element={<ComingSoon title="Organization Onboarding" />} />
          </Route>
        </Route>

        {/* ── Protected routes (redirect to /login if not logged in) ─────── */}
        <Route element={<ProtectedRoute />}>

          {/* Patient portal (own layout) */}
          <Route path="/portal/*" element={<PatientPortalPage />} />

          {/* Staff app routes */}
          <Route element={<AppLayout />}>
            <Route path="/"                  element={<Navigate to="/dashboard" replace />} />
            <Route path="/dashboard"         element={<DashboardPage />} />

            <Route path="/patients"          element={<PatientsPage />} />
            <Route path="/patients/new"      element={<PatientRegistrationPage />} />
            <Route path="/patients/:id"      element={<PatientProfilePage />} />

            <Route path="/providers"         element={<ProvidersPage />} />
            <Route path="/providers/new"     element={<ComingSoon title="Provider Registration" />} />

            <Route path="/appointments"      element={<AppointmentsPage />} />
            <Route path="/appointments/new"  element={<AppointmentBookingPage />} />
            <Route path="/appointments/:id"  element={<ComingSoon title="Appointment Detail" />} />

            <Route path="/clinical"          element={<ComingSoon title="Clinical Records" />} />
            <Route path="/clinical/new"      element={<ClinicalEncounterPage />} />
            <Route path="/clinical/:id"      element={<ClinicalEncounterPage />} />

            <Route path="/prescriptions"     element={<PrescriptionsPage />} />
            <Route path="/laboratory"        element={<LaboratoryPage />} />
            <Route path="/billing"           element={<BillingPage />} />
            <Route path="/notifications"     element={<NotificationsPage />} />
            <Route path="/settings"          element={<SettingsPage />} />
          </Route>
        </Route>

        {/* Catch-all → login */}
        <Route path="*" element={<Navigate to="/login" replace />} />

      </Routes>
    </BrowserRouter>
  )
}
