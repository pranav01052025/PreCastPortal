import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AssetsService {
 apiBaseUrl = environment.apiBaseUrl;
  constructor(private http:HttpClient) { }

getAllServices(page: number, pageSize: number) {
  return this.http.get(`${this.apiBaseUrl}/api/Asset?pageNumber=${page}&pageSize=${pageSize}`);
}
  getAssetById(assetId: string) {
    return this.http.get<any>(`${this.apiBaseUrl}/api/Asset/by-asset-id/${assetId}`);
  }

  createAsset(data: any) {
    return this.http.post(`${this.apiBaseUrl}/api/Asset`, data);
  }

  updateAsset(data: any) {
    return this.http.post(`${this.apiBaseUrl}/api/Asset/update`, data);
  }

  deleteAsset(id: string) {
    return this.http.delete(`${this.apiBaseUrl}/api/Asset/${id}`);
  }

  getCategories() {
  return this.http.get<string[]>(`${this.apiBaseUrl}/api/asset/categories`);
}

getSubCategories(category: string) {
  return this.http.get<string[]>(`${this.apiBaseUrl}/api/asset/subcategories?categoryId=${category}`);
}

validateAsset(assetCode: string): Observable<any> {
  const encodedCode = encodeURIComponent(assetCode);
  return this.http.get<any>(`${this.apiBaseUrl}/api/asset/validate?assetCode=${encodedCode}`);
}

getAssetTypeList(){
  return this.http.get<any>(`${this.apiBaseUrl}/api/Asset/assetTypeList`);
}

getAllAssetFilterData(payload: any): Observable<any> {
  return this.http.post(`${this.apiBaseUrl}/api/Search/GetAssetsFilter`, payload);
}

exportPdf(data:any){
  return this.http.post(`${this.apiBaseUrl}/api/Asset/export-pdf`,data,{responseType:'blob'});
}
}

