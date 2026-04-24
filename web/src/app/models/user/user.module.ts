export interface UserData {
  id: number;
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
  company: string;
  companyType: string;
  jobTitle: string;
  userType: string;
  userRole: string;
  phoneNumber: string;
  mobileNumber: string;
  userPhoto: string;
  isActive: boolean;
  isApproved: boolean;
  approvedBy: string;
  rejectReason: string;
  recStartDate: string;
  recEndDate: string;
  recBy: string;
  city:string;
  country:string;
  selectedCompany:'';
  selectedUser:'';
}

export interface signupuserdata {
  FirstName: string;
  LastName: string;
  Email: string;
  city: string;
  country: string;
  countryCode:string;
  userType: string;
  company: string;
  JobTitle: string;
  MobileNumber: string;
  userRole: string;
  registrationFromPortal: boolean;
  Password: string;
  recBy: string;
}

export interface signupuserdetails {
  FirstName: string;
  LastName: string;
  Email: string;
  city: string;
  country: string;
  countryCode: string;
  userType: string;
  company: string;
  JobTitle: string;
  MobileNumber: string;
  Password: string;

}

export interface ProfileData {
  UserId: string;
  FirstName: string;
  LastName: string;
  MobileNumber: string;
  RecBy: string;
}

export interface verifyOtp{
  Email: string;
  otp: string;
}

export interface verifyOtp{
  MobileNumber: string;
  otpForMobile: string;
}
