export interface SendOTP {
  email:string;
}

export interface VerifyOTP {
  email:string;
  otp:string;
}

export interface ResetPassword {
  email:string;
  password:string;
}
