import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root'
})
export class DefectService {
  private baseUrl = 'https://localhost:7074/api/defects';
  constructor(private http: HttpClient) { }
  getDefects(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/GetallDefects`);
  }
  createDefect(data: any) {
    return this.http.post(`${this.baseUrl}/create`, data);
  }
  assignDefect(data: any) {
    return this.http.post(`${this.baseUrl}/assign`, data);
  }
  addAction(data: any) {
    return this.http.post(`${this.baseUrl}/add-action`, data);
  }
  completeAction(data: any) {
    return this.http.post(`${this.baseUrl}/complete-action`, data);
  }
  // getUsers() {
  //   return this.http.get(`${this.baseUrl}/GetUsers`);
  // }
  // updateDefect(defect: any) {
  //   return this.http.post(`${this.baseUrl}/update`,defect);
  // }
  closeDefect(data: any) {
    return this.http.post(`${this.baseUrl}/close`, data);
  }
  deleteDefect(data: any) {
  return this.http.post(`${this.baseUrl}/deleteDefect`, data);
}
  deleteAttachment(id: string) {
  return this.http.delete(`${this.baseUrl}/delete-attachment/${id}`);
}
  updateDefect(defect: FormData) {
    return this.http.post(`${this.baseUrl}/update`,defect);
  }

  getUsers(): Observable<any[]> {
  return this.http.get<any[]>(`${this.baseUrl}/GetUsers`);
}

getProjects(): Observable<any[]> {
  return this.http.get<any[]>(`${this.baseUrl}/GetProjects`);
}
getAssets(): Observable<any[]> {
  return this.http.get<any[]>(`${this.baseUrl}/GetAssets`);
}
}
