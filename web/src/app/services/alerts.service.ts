import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import Swal from 'sweetalert2';

@Injectable({
  providedIn: 'root',
})
export class AlertsService {
  constructor(private http: HttpClient) { }

  alertTime = 5000;

  alertForLogout(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to log out?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, Logout',
        cancelButtonText: 'Cancel',
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  alertForDeleteDoor(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to delete the doors?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Delete',
        cancelButtonText: 'Cancel',
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }
  alertforReleasedQuotation(message: any): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: message,
        icon: 'success',
        confirmButtonText: 'OK',
        allowOutsideClick: false,
        allowEscapeKey: false,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
        },
      }).then((result) => {
        if (result.isConfirmed) {
          observer.next(result);
          observer.complete();
        }
      });
    });
  }

  warningAlert(title: any) {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: title,
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  successAlert(title: any) {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: title,
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

     confirmDeleteAlert(message: string): Promise<boolean> {
  return Swal.fire({
    title: 'Are you sure?',
    text: message,
    icon: 'question',
    showConfirmButton: true,
    confirmButtonText: 'Yes',
    showCancelButton: true,
  }).then((result) => result.isConfirmed);
}

errorAlertWrongCall(message?: string) {
  Swal.fire({
    toast: true,
    position: 'top-end',
    icon: 'warning',
    title: message || 'Oops, Something went wrong...!',
    showConfirmButton: false,
    timer: this.alertTime,
    // backdrop: false,
  });
}

  warningAlertToDeleteFloor() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'You cannot delete this floor!!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  alertForUserUpdate(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to confirm..?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        showCancelButton: true,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  alertForUserApproval(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to approve user..?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        showCancelButton: true,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  alertForUserRejection(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to reject user..?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        confirmButtonColor: 'custom_btn_success',
        showCancelButton: true,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  errorAlertForUser() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'error',
      title: 'You have entered wrong credientials...?',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  alertForDeleteJobOrder(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to delete job order..?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        showCancelButton: true,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  warningAlertForUser() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'User Alerady exists...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForLoginAuth() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'You are not allowed...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  alertForProductAdded(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',

        text: 'Do you want to Add Product..?',

        icon: 'question',

        showConfirmButton: true,

        confirmButtonText: 'Yes',

        showCancelButton: true,

        customClass: {
          popup: 'custom-swal-theme',

          confirmButton: 'custom-swal-theme',

          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);

        observer.complete();
      });
    });
  }

  alertForProductUpdate(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',

        text: 'Do you want to update Product information..?',

        icon: 'question',

        showConfirmButton: true,

        confirmButtonText: 'Yes',

        showCancelButton: true,

        customClass: {
          popup: 'custom-swal-theme',

          confirmButton: 'custom-swal-theme',

          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);

        observer.complete();
      });
    });
  }

  successAlertForUser() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Details updated successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForProductCreated() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Product created successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForProductUpdate() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Product updated successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForUserRegistration() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'User Registered successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForlogout() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Successfully logged out...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForPassword() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Password has changed successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  infoAlertForPassword() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'info',
      title: 'Old password does not match...!',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  warningAlertForPassword() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'You have entered Wrong email...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  successAlertForOTP() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'OTP sent successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForOTPVarification() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'OTP Verified successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  errorAlertForOTPVarification() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'error',
      title: 'OTP does not match...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  // Project Alerts
  successAlertForProjectCopy() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Project Copied successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForProject() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Project created successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForProjectUpdate() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Project updated successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  warningAlertForProject() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Project Name Alerady exists...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  // Quotations Alerts

  successAlertForQuotations() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Quotation Details saved successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForProjectJobOrderForm() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Project Job Order saved successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForProjectSpecificationForm() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Project Specification saved successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  // Report Alerts
  warningAlertForBattleFieldReport() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Battle Field report is not created yet...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForProjectSpecification() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Project Specification is not created yet...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForConsolidatedProductSpecification() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Consolidated Product Specification report is not created yet...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForConsolidatedSchedule() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Consolidated Schedule report is not created yet...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForProjectJobOrder() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Project Job Order report is not created yet...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  // Hardware Set Alerts
  successAlertForHardwareSet() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Hardware Set created successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForHardwareSetAssign() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Hardware Set assigned successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForHardwareSetNewRevision() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'New Revision created successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  successAlertForHardwareSetUpdate() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Hardware Set updated successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  warningAlertHardwareSetExist() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Hardware Set name already Exist...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertHardwareSetQuotationGenertaion() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Please assign the hardware Sets...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  // Auth Alerts
  warningAlertForAdminAuth() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'You do not have permission...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  //Project Information Alerts

  warningAlertForDataProcessInDoorSchedule() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'info',
      title: 'Floor plan data upload is in progress...',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForSelectedDoorGroupCount() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Can not split single door...',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForDxfInUse() {
    Swal.fire({
      position: 'center',
      icon: 'warning',
      title: 'Floor plan is in use...',
      showConfirmButton: false,
      // timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForAlreadyProjectPresent() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'One of the product exists...',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForNoProductPresent() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Please select product...',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  errorAlert(title: any) {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'error',
      title: title,
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  errorAlertForFileDownload(title: any) {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'error',
      title: 'File Not Generated...',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  successAlertForProductAdded() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: 'Product added successfully...',
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  warningAlertForProduct() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Products Alerady exists...!',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  alertForCurrencyAdded(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',

        text: 'Do you want to Add Currency..?',

        icon: 'question',

        showConfirmButton: true,

        confirmButtonText: 'Yes',

        showCancelButton: true,

        customClass: {
          popup: 'custom-swal-theme',

          confirmButton: 'custom-swal-theme',

          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);

        observer.complete();
      });
    });
  }

  alertForCurrencyUpdate(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',

        text: 'Do you want to Update Currency..?',

        icon: 'question',

        showConfirmButton: true,

        confirmButtonText: 'Yes',

        showCancelButton: true,

        customClass: {
          popup: 'custom-swal-theme',

          confirmButton: 'custom-swal-theme',

          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);

        observer.complete();
      });
    });
  }

  successAlertForCurrencyCreated() {
    Swal.fire({
      toast: true,

      position: 'top-end',

      icon: 'success',

      title: 'Currency created successfully...',

      showConfirmButton: false,

      timer: this.alertTime,
    });
  }

  successAlertForCurrencyUpdated() {
    Swal.fire({
      toast: true,

      position: 'top-end',

      icon: 'success',

      title: 'Currency Updated successfully...',

      showConfirmButton: false,

      timer: this.alertTime,
    });
  }

  warningAlertForfudgedData() {
    Swal.fire({
      toast: false,
      position: 'center',
      icon: 'warning',
      title: 'You have fudged the data, Which is illegal...!',
      showConfirmButton: false,
      showCloseButton: true,
      showCancelButton: false,
      backdrop: true,
    });
  }

  alertForDeleteHardwareSet(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to delete hardware set..? Deleting the hardware set will also remove the Quotation and Quotation options.',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        showCancelButton: true,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  alertForDelete(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to delete?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        showCancelButton: true,
        cancelButtonText: 'No',
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  alertForFloorPlan(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to delete Floor Plan?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        showCancelButton: true,
        cancelButtonText: 'No',
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

alertForProductIsUsed(): Observable<any> {
  return new Observable((observer) => {
    Swal.fire({
      title: 'Product In Use',
      text: 'This product is already in use and cannot be deleted.',
      icon: 'warning',
      showConfirmButton: true,
      confirmButtonText: 'OK',
      customClass: {
        popup: 'custom-swal-theme',
        confirmButton: 'custom-swal-theme',
      },
    }).then((result) => {
      observer.next(result);
      observer.complete();
    });
  });
}


  alertForDeleteProduct(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to delete product?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        showCancelButton: true,
        cancelButtonText: 'No',
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  alertForCreateHardwareSet(HSName: any): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',

        text:
          'This product set is available in Hardware Set ' +
          HSName +
          '. Do you still want to Continue..?',

        icon: 'question',

        showConfirmButton: true,

        confirmButtonText: 'Yes',

        showCancelButton: true,

        customClass: {
          popup: 'custom-swal-theme',

          confirmButton: 'custom-swal-theme',

          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);

        observer.complete();
      });
    });
  }

  alertForClearHardwareSet(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',

        text: 'Do you want to Clear All Hardware Set Assignment..?',

        icon: 'question',

        showConfirmButton: true,

        confirmButtonText: 'Yes',

        showCancelButton: true,

        customClass: {
          popup: 'custom-swal-theme',

          confirmButton: 'custom-swal-theme',

          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);

        observer.complete();
      });
    });
  }

  alertForClearHardwareSetAssignedToDoor(title: any): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: title,

        text: 'Do you want to remove it..?',

        icon: 'question',

        showConfirmButton: true,

        confirmButtonText: 'Yes',

        showCancelButton: true,

        customClass: {
          popup: 'custom-swal-theme',

          confirmButton: 'custom-swal-theme',

          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);

        observer.complete();
      });
    });
  }

  alertForDeleteHardwareSetdata(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',

        text: 'Do you want to Delete All Hardware Set..?',

        icon: 'question',

        showConfirmButton: true,

        confirmButtonText: 'Yes',

        showCancelButton: true,

        customClass: {
          popup: 'custom-swal-theme',

          confirmButton: 'custom-swal-theme',

          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);

        observer.complete();
      });
    });
  }

  alertForAllDoorsAssigned(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Hardware set is not assigned to all doors',
        text: 'Do you want to continue..?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        showCancelButton: true,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
        backdrop: true,
        allowOutsideClick: false,
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  alertForEmptyHardwareSet(title: any, text: any): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: title,
        text: text,
        icon: 'info',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        confirmButtonColor: 'custom_btn_danger',
        showCancelButton: false,
        showCloseButton: false,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          // cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  infoAlert(title: any) {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'info',
      title: title,
      showConfirmButton: false,
      timer: this.alertTime,
    });
  }

  alertForProjectRejection(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to reject project..?',
        icon: 'question',
        showConfirmButton: true,
        confirmButtonText: 'Yes',
        confirmButtonColor: 'custom_btn_success',
        showCancelButton: true,
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom-swal-theme',
          cancelButton: 'custom-swal-theme',
        },
      }).then((result) => {
        observer.next(result);
        observer.complete();
      });
    });
  }

  warningAlertForEmail() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Email already exists',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  warningAlertForMobileNumber() {
    Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'warning',
      title: 'Mobile number already exists',
      showConfirmButton: false,
      timer: this.alertTime,
      backdrop: false,
    });
  }

  confirmWithDownload(title: string, text: string, onDownload: () => void) {
    Swal.fire({
      title: title,
      text: text,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Download',
      confirmButtonColor: 'custom_btn_success',
      cancelButtonText: 'Cancel',
      customClass: {
        popup: 'custom-swal-theme',
        confirmButton: 'custom-swal-theme m-2',
        cancelButton: 'custom-swal-theme',
      },
      buttonsStyling: false,
    }).then((result) => {
      if (result.isConfirmed) {
        onDownload();
      }
    });
  }

  confirmManualUploadWithRevision(): Observable<any> {
    return new Observable((observer) => {
      Swal.fire({
        title: 'Previous Upload Found',
        text: 'Do you want to delete the last upload and re-upload with same revision, or continue with a new revision?',
        icon: 'question',
        showCancelButton: true,
        showDenyButton: true,
        confirmButtonText: 'Delete & Re-Upload',
        denyButtonText: 'Continue with New Revision',
        cancelButtonText: 'Cancel',
        customClass: {
          popup: 'custom-swal-theme',
          confirmButton: 'custom_btn_success m-1',
          denyButton: 'custom_btn_danger m-1',
          cancelButton: 'custom_btn_dark m-2',
        },
        buttonsStyling: false,
      }).then((result) => {
        if (result.isConfirmed) {
          observer.next({ action: 'delete' });
        } else if (result.isDenied) {
          observer.next({ action: 'continue' });
        } else {
          observer.next({ action: 'cancel' });
        }
        observer.complete();
      });
    });
  }
}