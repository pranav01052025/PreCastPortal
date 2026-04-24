import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Cookie } from 'ng2-cookies';
import { environment } from 'src/environments/environment';
import { UserData } from '../models/user/user.module';
import { Observable } from 'rxjs';
import { ChangePassword } from '../models/user/ChangePassword';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  apiBaseUrl = environment.apiBaseUrl;
  email: string | undefined;

  constructor(private http: HttpClient) {}

  Login(loginObj: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/login',
      loginObj
    );
  }
  LoginUserStatus(loginObj: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/CheckIsTokenMatches',
      loginObj
    );
  }
  GetById(id: any) {
    return this.http.get<any>(this.apiBaseUrl + '/api/Authentication/', id);
  }

  getNotApprovedUserList(): Observable<UserData[]> {
    return this.http.get<UserData[]>(
      this.apiBaseUrl + '/api/Authentication/NotApprovedUserList'
    );
  }

  Logout(loginObj: any) {
    Cookie.deleteAll();
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/logout',
      loginObj
    );
  }

  UserRegister(UserObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/registeruser/',
      UserObj
    );
  }

  UpdateUser(UserObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/UpdateUser',
      UserObj
    );
  }
  uploadImage(id: any, file: any): Observable<any> {
    const apiUrl = this.apiBaseUrl + '/api/Image/SaveImageData/';
    const formData = new FormData();
    if (file != null) {
      formData.append('file', file, file.name);
    }
    formData.append('data', id);

    const options = {
      headers: new HttpHeaders().set('Accept', 'application/json'),
    };

    return this.http.post<any>(apiUrl, formData, options);
  }
  saveUserSignature(UserId: any, file: any): Observable<any> {
    const apiUrl =
      this.apiBaseUrl + '/api/Authentication/SaveUserSignature/' + UserId;
    const formData = new FormData();
    if (file != null) {
      formData.append('file', file, file.name);
    }

    const options = {
      headers: new HttpHeaders().set('Accept', 'application/json'),
    };

    return this.http.post<any>(apiUrl, formData, options);
  }
  UserTypeList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/UserTypeList'
    );
  }
  CompanyList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/CompanyList'
    );
  }

  UserRoleList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/UserRoleList'
    );
  }

  GetUserByEmail(email: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/GetUserByEmail/' + email
    );
  }

  ApproveUser(userType: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/ApproveUser',
      userType
    );
  }

  ChangePassword(email: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/ChangePassword/',
      email
    );
  }

  GetUserImage(userId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/GetUserImage/' + userId
    );
  }

  SendOTPToMail(data: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/SendOTPToMail',
      data
    );
  }
  VerifyOTP(email: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/VerifyOTP/',
      email
    );
  }
  ResetPassword(password: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/ResetPassword/',
      password
    );
  }

  getActiveUserList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/ActiveUserList/'
    );
  }
  getRevitAddInList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/GetRevitAddInList/'
    );
  }

  getExternalUsers() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/GetExternalUsers'
    );
  }
  getRejectedUserList(): Observable<UserData[]> {
    return this.http.get<UserData[]>(
      this.apiBaseUrl + '/api/Authentication/RejectedUserList'
    );
  }

  authenticateUser(otpModel: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/TwoStepVerification/VerifyOTP',
      otpModel
    );
  }
  sendOTP(email: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/TwoStepVerification/SendOTPToMail/' + email,
      email
    );
  }
  downloadRevitAddIn(userId: any, fileName: string): Observable<any> {
    return this.http.get(
      this.apiBaseUrl +
        '/api/Authentication/DownloadRevitAddIn/' +
        fileName +
        '/' +
        userId,
      { responseType: 'blob' }
    );
  }

  UpdateDocReadFlag(userId: any, docReadFlag: boolean): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/UpdateDocReadFlag',
      { userId, docReadFlag }
    );
  }

  getcurrencylist() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Currency/GetCurrencyList'
    );
  }

  Addcurrency(currencyobj: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Currency/SaveCurrencyType',
      currencyobj
    );
  }
  updateCurrencyType(currencyobj: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Currency/UpdateCurrencyType',
      currencyobj
    );
  }

  sendcontactusInfo(contactusobj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/sendEmailToLeads',
      contactusobj
    );
  }

  sendOTPOnEmail(data: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/SendOTPOnEmail',
      data
    );
  }
  verifyOTPForEmail(verifyOtp: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/VerifyOTPForEmail',
      verifyOtp
    );
  }
  sendOTPForMobileNumber(data: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/SendOTPOnMobile',
      data
    );
  }
  verifyOTPForMobileNumber(verifyOTP: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Authentication/VerifyOTPForMobile',
      verifyOTP
    );
  }
}
