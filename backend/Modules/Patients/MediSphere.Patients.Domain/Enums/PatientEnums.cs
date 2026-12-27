namespace MediSphere.Patients.Domain.Enums;

public enum Gender { Unknown, Male, Female, Other }

public enum BloodType { Unknown, APositive, ANegative, BPositive, BNegative, ABPositive, ABNegative, OPositive, ONegative }

public enum MaritalStatus { Unknown, Single, Married, Divorced, Widowed, Separated }

public enum PatientStatus { Active, Inactive, Deceased }

public enum AllergyType { Drug, Food, Environmental, Other }

public enum AllergySeverity { Mild, Moderate, Severe, LifeThreatening }

public enum ContactRelationship { Spouse, Parent, Child, Sibling, Friend, Guardian, Other }
