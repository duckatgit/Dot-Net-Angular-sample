import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { Store } from '@ngrx/store';
import { UserData } from '../../../models/user.models';
import { loadUsers } from '../../../ngrx/user-ngrx/user.actions';
import { UserServiceService } from '../../../services/user.service';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { NumberOnlyDirective } from '../../../directive/number-only.directive';
import { SnackbarService } from '../../../services/snackbar.service';

@Component({
  selector: 'app-user-add',
  standalone: true,
  templateUrl: './user-add.component.html',
  styleUrl: './user-add.component.css',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    NumberOnlyDirective,
  ],
})
export class UserAddComponent implements OnInit {
  userForm!: FormGroup;
  private unsubscribe$ = new Subject<void>();
  id!: string;

  constructor(
    private fb: FormBuilder,
    private userService: UserServiceService,
    private store: Store,
    private router: Router,
    private route: ActivatedRoute,
    private snackbar: SnackbarService
  ) {}

  ngOnInit(): void {
    this.createUserForm();

    this.route.params.pipe(takeUntil(this.unsubscribe$)).subscribe((params) => {
      this.id = params['id'];
      if (this.id) {
        this.getUser();
      }
    });
  }

  private createUserForm(): void {
    this.userForm = this.fb.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      address: ['', Validators.required],
      phoneNumber: [
        '',
        [
          Validators.required,
          Validators.pattern('^[0-9]{10}$'),
          Validators.maxLength(10),
        ],
      ],
    });
  }

  getUser(): void {
    this.userService
      .getUserById(this.id)
      .pipe(takeUntil(this.unsubscribe$))
      .subscribe({
        next: (userData) => {
          const users = userData[0];

          this.userForm.patchValue({
            name: users.name,
            email: users.email,
            address: users.address,
            phoneNumber: users.phoneNumber,
          });
        },
        error: (err) => {
          this.snackbar.error("'An error occurred while fetching the User.'");
        },
      });
  }

  cancel(): void {
    this.router.navigate(['/user']);
  }

  onSubmit(): void {
    if (this.userForm.valid) {
      const newUser: UserData = this.userForm.value;
      if (this.id) {
        newUser.id = this.id;
      }
      this.userService.addUser(newUser).subscribe({
        next: (user) => {
          if (user.data.message) {
            this.snackbar.error(user.data.message);
            return;
          }
          if (user?.data?.data?.statusCode === 200) {
            if (!this.id) {
              this.snackbar.success('User Created Successfully');
            } else {
              this.snackbar.success('User Updated Successfully');
            }
            this.store.dispatch(loadUsers());
            this.router.navigate(['/user']);
          }
        },
        error: (err) => {
          console.error('Error adding user:', err);
          this.snackbar.error("'An error occurred while Creating User.'");
        },
      });
    } else {
      this.snackbar.error("'Please fill all the required fields'");
    }
  }

  ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
