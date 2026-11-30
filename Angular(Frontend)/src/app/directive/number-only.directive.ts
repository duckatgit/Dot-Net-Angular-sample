import { Directive, HostListener } from '@angular/core';
import { NgControl } from '@angular/forms';

@Directive({
  selector: '[appNumberOnly]',
  standalone: true
})
export class NumberOnlyDirective {
  constructor(private ngControl: NgControl) {}

  @HostListener('keydown', ['$event']) onKeyDown(event: KeyboardEvent) {
    if (
      event.key === 'Backspace' ||
      event.key === 'Tab' ||
      event.key === 'Escape' ||
      event.key === 'Enter' ||
      event.key === '.'
    ) {
      return;
    }

    if (
      event.ctrlKey &&
      (event.key === 'a' || event.key === 'c' || event.key === 'x')
    ) {
      return;
    }

    if ((event.key < '0' || event.key > '9') && event.key !== 'Delete') {
      event.preventDefault();
    }
  }

  @HostListener('input', ['$event']) onInput(event: Event) {
    const input = this.ngControl.value;

    this.ngControl.control?.setValue(input.replace(/[^0-9]/g, ''));
  }
}
