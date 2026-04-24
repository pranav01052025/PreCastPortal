import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { api_constants } from '../Constants/api_constants';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CompanyService {

  constructor(
    private http: HttpClient
  ) { }

  AddCompany(company: any) {
    return this.http.post<any>(api_constants.add_company_api_path, company);
  }
  GetAllCompany(): any {
    return this.http.get<any>(api_constants.get_all_company_api_path);
  }
  GetCompanyById(companyId: string): any {
    const url = `${api_constants.get_company_by_companyID_api_path}?ID=${companyId}`;
    return this.http.get<any>(url);
  }
  UpdateCompany(company: any): any {
    return this.http.post<any>(api_constants.update_company_api_path, company);
  }
  GetCompanyProjectsByCompanyID(companyID: string): any {
    const url = `${api_constants.get_projects_by_companyID_api_path}${companyID}`;
    return this.http.get<any>(url);
  }

  GetCompanyByIndustryName(name: string): any {
    const params = new HttpParams().set('name', name);
    return this.http.get<any>(`${api_constants.get_Company_By_IndustryName_api_path}`, { params });
  }

  GetCompanyByProjectName(name: string): any {
    const params = new HttpParams().set('name', name);
    return this.http.get<any>(`${api_constants.get_Company_By_ProjectName_api_path}`, { params });
  }

  GetCompanyByCountryName(name: string): any {
    const params = new HttpParams().set('name', name);
    return this.http.get<any>(`${api_constants.get_Company_By_CountryName_api_path}`, { params });
  }

  GetCompanyByCityName(name: string): any {
    const params = new HttpParams().set('name', name);
    return this.http.get<any>(`${api_constants.get_Company_By_CityName_api_path}`, { params });
  }

  DeleteCompany(Company: any): Observable<any> {
    return this.http.post<any>(api_constants.delete_Company, Company);
  }

  DeleteContact(Contact: any): Observable<any> {
    return this.http.post<any>(api_constants.delete_CompanyContact, Contact);
  }

  ContactHubGeneratePdf(data: any): Observable<Blob> {
    return this.http.post<Blob>(api_constants.ContactHub_Generate_Pdf_api_path, data, {
      responseType: 'blob' as 'json',
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
      })
    });
  }
   GetAllCompanyList(): any {
    return this.http.get<any>(api_constants.get_all_companylist_api_path);
  }
}
