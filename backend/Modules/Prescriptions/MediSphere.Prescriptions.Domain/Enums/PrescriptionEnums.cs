namespace MediSphere.Prescriptions.Domain.Enums;

public enum PrescriptionStatus
{
    Draft,
    Active,
    Dispensed,
    Completed,
    Cancelled,
    Expired,
}

public enum RouteOfAdministration
{
    Oral, Intravenous, Intramuscular, Subcutaneous,
    Topical, Inhalation, Sublingual, Rectal, Ophthalmic, Other,
}

public enum FrequencyUnit { Daily, TwiceDaily, ThreeTimesDaily, FourTimesDaily, Weekly, AsNeeded, Other }

public enum DurationUnit { Days, Weeks, Months }

public enum RefillStatus { Pending, Filled, Cancelled }
