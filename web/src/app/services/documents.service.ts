import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root',
})
export class DocumentsService {
  apiBaseUrl = environment.apiBaseUrl;

  constructor(private http: HttpClient) {}
  getIncomingCorrespondece(projectId: any): Observable<any> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Document/GetIncomingCorrespondece/' + projectId
    );
  }
  getOutgoingCorrespondece(projectId: any): Observable<any> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Document/GetOutgoingCorrespondece/' + projectId
    );
  }

  uploadImage(file: any,number:any,name:any,address:any): Observable<any> {
    var blob=file
    if(!file.includes("data")){
      file=null
    }
    else{
       blob= this.convertBase64ToFile(file,number+".jpg")
    }

    const apiUrl = this.apiBaseUrl + '/api/Image/SaveLoginPageImages/';
    const formData = new FormData();
    // if (file != null) {
      formData.append('file', blob);
      formData.append('name',name);
      formData.append('address',address)
      formData.append('id',number)
    // }

    const options = {
      headers: new HttpHeaders().set('Accept', 'application/json'),
    };

    return this.http.post<any>(apiUrl, formData, options);
  }



  convertBase64ToFile(base64String: string, fileName: string): File {
    // Extract the mime type and Base64 content
    const [metadata, content] = base64String.split(',');
    //const mime = metadata.match(/:(.*?);/)[1];

    // Decode the Base64 content to binary
    const binary = atob(content);
    const array = new Uint8Array(binary.length);
    for (let i = 0; i < binary.length; i++) {
      array[i] = binary.charCodeAt(i);
    }

    // Create a Blob and then a File object
    const blob = new Blob([array], { type: 'image/jpg' });
    return new File([blob], fileName, { type: 'image/jpg' });
  }

  getLoginImageDetails(){
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Image/GetLoginPageImageDetails'
    );
  }

  getDocumentUrl(filename: string): string {
    return `${this.apiBaseUrl}/api/Document/GetDocument/${filename}`;
  }
}
