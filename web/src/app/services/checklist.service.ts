import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { lastValueFrom, Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
@Injectable({
  providedIn: 'root',
})
export class ChecklistService {
  apiBaseUrl = environment.apiBaseUrl;
  private baseUrl = `${this.apiBaseUrl}/api/Checklist`;
  private baseUrl2 = `${this.apiBaseUrl}/api/ChecklistQuestion`;
  private imageBaseUrl = `${environment.apiBaseUrl}/api/ChecklistImage`;

  constructor(private http: HttpClient) {}

  getAllChecklists() {
    return this.http.get<any[]>(
      this.apiBaseUrl + '/api/Checklist/GetAllChecklists',
    );
  }

  getAllChecklistsForAdmin(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/GetAllChecklistsForAdmin`);
  }

  getAllChecklistsByUserId(userId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/GetAllChecklists/${userId}`);
  }

  getChecklistById(checklistId: string): Observable<any> {
    return this.http.get<any>(
      `${this.baseUrl}/GetChecklistById/${checklistId}`,
    );
  }

  createChecklist(payload: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/CreateChecklist`, payload);
  }

  updateChecklist(payload: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/UpdateChecklist`, payload);
  }

  getQuestionById(checklistItemId: string): Observable<any> {
    return this.http.get<any>(
      `${this.baseUrl2}/GetQuestionById/${checklistItemId}`,
    );
  }

  createQuestion(payload: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl2}/CreateQuestion`, payload);
  }

  updateQuestion(payload: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl2}/UpdateQuestion`, payload);
  }

  createCategory(payload: any): Observable<any> {
    return this.http.post<any>(
      `${this.baseUrl2}/CreateChecklistCategory`,
      payload,
    );
  }

  getChecklistCategory(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl2}/GetChecklistCategory`);
  }

  uploadChecklistItemImage(file: File, checklistItemId: string): Promise<any> {
    const formData = new FormData();
    formData.append('file', file);
    return lastValueFrom(
      this.http.post<any>(
        `${this.imageBaseUrl}/SaveChecklistItemImage/${checklistItemId}`,
        formData,
      ),
    );
  }

  uploadMultipleChecklistImages(
    files: File[],
    checklistItemIds: string[],
  ): Promise<any> {
    const formData = new FormData();
    files.forEach((f) => formData.append('files', f));
    checklistItemIds.forEach((id) => formData.append('checklistItemIds', id));
    return lastValueFrom(
      this.http.post<any>(`${this.imageBaseUrl}/SaveMultipleImages`, formData),
    );
  }

  getImageUrl(relativeUrl: string | null): string | null {
    if (!relativeUrl) return null;
    if (relativeUrl.startsWith('http')) return relativeUrl;
    return `${environment.apiBaseUrl}/${relativeUrl}`;
  }

  deleteChecklistItemImage(checklistItemId: string): Observable<any> {
    return this.http.delete<any>(
      `${this.imageBaseUrl}/DeleteChecklistItemImage/${checklistItemId}`,
    );
  }
  deleteChecklist(checklistId: string): Observable<any> {
    return this.http.delete<any>(
      `${this.baseUrl}/DeleteChecklist/${checklistId}`,
    );
  }

  deleteQuestion(questionId: string): Observable<any> {
    return this.http.delete<any>(
      `${this.baseUrl2}/DeleteQuestion/${questionId}`,
    );
  }
}
