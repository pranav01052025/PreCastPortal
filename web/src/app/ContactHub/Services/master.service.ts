import { Injectable } from '@angular/core';
import { Industry, JobTitle } from '../Models/contacthub_models';
import { Observable } from 'rxjs';
import { api_constants } from '../Constants/api_constants';
import { HttpClient } from '@angular/common/http';
import { CityList, CountryList } from 'src/app/models/project/project';

@Injectable({
  providedIn: 'root'
})
export class MasterService {

  constructor(
    private http: HttpClient
  ) { }

  // Industry Master

  AddIndustry(objAddIndustryClass: any): Observable<any> {
    return this.http.post<any>(api_constants.add_industry_api_path, objAddIndustryClass);
  }

  UpdateIndustry(update: any): Observable<any> {
    return this.http.post<any>(api_constants.update_industry_api_path, update);
  }

  DeleteIndustry(Industry: any): Observable<any> {
    return this.http.post<any>(api_constants.delete_industry, Industry);
  }

  GetAllIndustry(): Observable<string[]> {
    return this.http.get<string[]>(api_constants.get_all_industry_api_path);
  }

  GetIndustryByIndustryID(IndustryID: string) {
    return this.http.post(api_constants.get_industry_by_industryID_api_path, IndustryID);
  }

  // Industry Master

  AddJobTitle(objAddJobTitleClass: any): Observable<any> {
    return this.http.post<any>(api_constants.add_job_title_api_path, objAddJobTitleClass);
  }

  UpdateJobTitle(update: any): Observable<any> {
    return this.http.post<any>(api_constants.update_job_title_api_path, update);
  }

  DeleteJobTitle(JobTitle: any): Observable<any> {
    return this.http.post<any>(api_constants.delete_job_title, JobTitle);
  }

  GetAllJobTitle(): Observable<JobTitle[]> {
    return this.http.get<JobTitle[]>(api_constants.get_all_job_title_api_path);
  }

  GetJobTitleByJobTitleID(JobTitleID: string) {
    return this.http.post(api_constants.get_job_title_By_jobtitleID_api_path, JobTitleID);
  }

  getAllCountries(): Observable<CountryList[]> {
    return this.http.get<any>(api_constants.get_all_countries_list_api_path);
  }
  
  GetCountryCode(country: string): any {
    const url = `${api_constants.get_country_code_list_api_path}/${country}`;
    return this.http.get<any>(url);
  }

  getCitiesByCountry(country: any): Observable<CityList[]> {
    const encodedState = encodeURIComponent(country);
    const url = `${api_constants.get_city_list_api_path}${encodedState}`;
    return this.http.get<any>(url);
    }

  getAllCurrencyList(): any {
    return this.http.get<any>(api_constants.get_currency_list_api_path)
  }

}