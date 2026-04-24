import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { catchError, Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PdfGenerateService {
  apiBaseUrl = environment.apiBaseUrl;

  constructor(private http: HttpClient) { }

  generatePdf(data: any, filename: string, columnWidths: number[], headers: string[]): Observable<Blob> {
    const payload = {
      data: data,
      filename: filename,
      Columnwidths: columnWidths,
      heders: headers
    };

    return this.http.post<Blob>(`${this.apiBaseUrl}/api/pdf/generate`, payload, {
      responseType: 'blob' as 'json',
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
      })
    });
  }


generateProjectPdf(
  data: any,
  filename: string,
  columnWidths: number[],
  headers: string[],
  CurrentRevision:any,
  CompareRevision:any

): Observable<Blob> {
  const payload = {
    data: data,
    filename: filename,
    Columnwidths: columnWidths,
    heders: headers,
    currentRevision:CurrentRevision,
    compareRevision:CompareRevision
  };

  return this.http.post<Blob>(`${this.apiBaseUrl}/api/Pdf/generateprojectpdf`, payload, {
    responseType: 'blob' as 'json',
    headers: new HttpHeaders({
      'Content-Type': 'application/json',
    }),
  });
}


  generateMoodBoardpdf(data: any, entityId: string, projectCode:string,IsProjectMoodBoard:boolean): Observable<Blob> {

    const payload = {
      moodBoardsData: data,
      entityId:entityId,
      projectCode:projectCode,
      isProjectMoodBoard:IsProjectMoodBoard
    };

    return this.http.post<Blob>(`${this.apiBaseUrl}/api/Pdf/generatemoodboard`, payload, {
      responseType: 'blob' as 'json',
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
      })
    });
  }


}

