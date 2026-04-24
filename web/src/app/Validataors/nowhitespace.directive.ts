import { Directive } from '@angular/core';
import {
  NG_VALIDATORS,
  Validator,
  ValidationErrors,
  AbstractControl,
  ValidatorFn,
} from '@angular/forms';

@Directive({
  selector: '[noWhiteSpace]',
  providers: [
    { provide: NG_VALIDATORS, useExisting: NoWhitespaceDirective, multi: true },
  ],
})
export class NoWhitespaceDirective implements Validator {
  constructor() {}

  validate(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }
}
