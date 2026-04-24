import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TaskService {

  constructor(private http: HttpClient) { }

  private apiBaseUrl = environment.apiBaseUrl;

  getTask(projectId: number): Observable<any> {
    return this.http.get<any>(`${this.apiBaseUrl}/api/Task?projectId=${projectId}`);
  }

  addTask(taskData: any): Observable<any> {
    return this.http.post<any>(`${this.apiBaseUrl}/api/Task`, taskData);
  } 

  getFilteredData(taskData: any): Observable<any> {
    return this.http.post<any>(`${this.apiBaseUrl}/api/Task/GetFilteredTasks`, taskData);
  } 

  updateTask(id: number, taskData: any): Observable<any> {
    return this.http.put<any>(`${this.apiBaseUrl}/api/Task/${id}`, taskData);
  }

  deleteTask(id: number, projectId: number): Observable<any> {
    return this.http.delete<any>(`${this.apiBaseUrl}/api/Task/${id}?projectId=${projectId}`);
  }  

  getProject(userId:any): Observable<any> {
    return this.http.get<any>(`${this.apiBaseUrl}/api/Projects/GetProjectsByUser/${userId}`);
  }

  getUsers(): Observable<any> {
    return this.http.get<any>(`${this.apiBaseUrl}/api/Authentication/ActiveUserList`);
  }

}
