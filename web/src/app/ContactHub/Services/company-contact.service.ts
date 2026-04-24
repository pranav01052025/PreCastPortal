import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { api_constants } from '../Constants/api_constants';
import { environment } from 'src/environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CompanyContactService {
  apiBaseUrl = environment.apiBaseUrl;
  constructor(
    private http: HttpClient
  ) { }

  GetAllJobTitle(): any {
    return this.http.get<any>(api_constants.get_all_job_title_api_path);
  }
  AddCompanyContact(contact: any): any {
    return this.http.post<any>(api_constants.add_company_contact_api_path, contact);
  }
  GetCompanyContactsByCompanyID(companyID: string): any {
    const url = `${this.apiBaseUrl}/api/Company/GetCompanyContactsByCompanyID/${companyID}`;
    return this.http.get<any>(url);
  }
  GetCompanyContactByCompanyContactID(companyContactID: string): any {
    const url = `${api_constants.get_company_contact_By_companycontactID_api_path}?ID=${companyContactID}`;
    return this.http.get<any>(url);
  }
  UpdateCompanyContact(contact: any): any {
    return this.http.post<any>(api_constants.update_company_contact_api_path, contact);
  }
  GetCompanyContactByContactName(name: string): any {
    const params = new HttpParams().set('name', name);
    return this.http.get<any>(`${api_constants.get_CompanyContacts_By_ContactName_api_path}`, { params });
  }
  IsContactNameExist(name: string) {
    const params = new HttpParams().set('name', name);
    return this.http.get<any>(`${api_constants.isContactName_exist_api_path}`, { params });
  }
  IsUpdateContactNameExist(name: string, companyContactID: string) {
    const url = `${api_constants.isUpdateContactName_exist_api_path}/${name}/${companyContactID}`
    return this.http.get<any>(url);
  }

  // GetCompanyFilter(
  //   Companyname: string,
  //   IndustryName: string,
  //   ContactName: string,
  //   Projectname: string,
  //   country: string,
  //   city: string
  // ): Observable<any> {
  //   return this.http.get<any[]>(
  //     this.apiBaseUrl +
  //       '/api/Company/GetCompanyFilter/' +
  //       Companyname +
  //       '/' +
  //       IndustryName +
  //       '/' +
  //       ContactName +
  //       '/' +
  //       Projectname +
  //       '/' +
  //       country +
  //       '/' +
  //       city
  //   );
  // }
  // GetCompanyFilter(filterdata: any, pageIndex: number, itemsPerPage: number): Observable<any> {
  //   const companyName = encodeURIComponent(filterdata.companyName || '-');
  //   const industryName = encodeURIComponent(filterdata.industryName || '-');
  //   const contactName = encodeURIComponent(filterdata.contactName || '-');
  //   const projectName = encodeURIComponent(filterdata.projectName || '-');
  //   const countryName = encodeURIComponent(filterdata.countryName || '-');
  //   const cityName = encodeURIComponent(filterdata.cityName || '-');

  //   const url = `${this.apiBaseUrl}/api/Company/GetCompanyFilter/` +
  //     `${companyName}/` +
  //     `${industryName}/` +
  //     `${contactName}/` +
  //     `${projectName}/` +
  //     `${countryName}/` +
  //     `${cityName}/` +
  //     `${pageIndex}/` +
  //     `${itemsPerPage}`

  //   return this.http.get<any[]>(url);
  // }

  GetCompanyFilter(filterData: any, pageIndex: number, itemsPerPage: number): Observable<any> {
    const payload = {
      ...filterData,
      pageIndex,
      itemsPerPage
    };

    const url = `${this.apiBaseUrl}/api/Company/GetCompanyFilter`;
    return this.http.post<any>(url, payload);
  }

}
