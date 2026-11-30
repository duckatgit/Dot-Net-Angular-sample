import { Component, inject, OnInit, ViewChild } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatInputModule } from '@angular/material/input';
import { UserData } from '../../../models/user.models';
import { userConstrant } from '../../../constrants/user.constrant';
import { Store } from '@ngrx/store';
import { UserServiceService } from '../../../services/user.service';
import { selectAllUsers } from '../../../ngrx/user-ngrx/user.selectors';
import { loadUsers } from '../../../ngrx/user-ngrx/user.actions';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { SnackbarService } from '../../../services/snackbar.service';
import { DeleteConfirmationComponent } from '../../../shared/delete-confirmation/delete-confirmation.component';
import { MatDialog } from '@angular/material/dialog';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatFormFieldModule,
    MatInputModule,
    MatInputModule,
    MatTableModule,
    MatIconModule,
    MatSortModule,
    MatPaginatorModule,
  ],
  templateUrl: './user-list.component.html',
  styleUrl: './user-list.component.css',
})
export class UserListComponent implements OnInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort | null;

  displayedColumns = userConstrant.displayUserColumn;
  dataSource = new MatTableDataSource<UserData>();

  stores = inject(Store<{ user: UserData[] }>);
  readonly service = inject(UserServiceService);
  private snackbar = inject(SnackbarService);
  public dialog = inject(MatDialog);
  usersList$ = this.stores.select(selectAllUsers);

  ngOnInit(): void {
    this.stores.dispatch(loadUsers());
    this.usersList$.subscribe((users) => {
      if (users) {
        this.dataSource.data = users;
      } else {
        this.dataSource.data = [];
      }
    });
  }

  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  calculateSerialNumber(index: number): number {
    return this.paginator?.pageIndex * this.paginator?.pageSize + index + 1;
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  deleteUser(id: string): void {
    const dialogRef = this.dialog.open(DeleteConfirmationComponent, {
      width: '350px',
      disableClose: true,
      data: {
        title: 'Delete this user?',
        content: 'You want to remove this user?',
      },
    });
    dialogRef.afterClosed().subscribe(async (response: boolean) => {
      if (response === true) {
        this.service.deleteUser(id).subscribe({
          next: (data) => {
            if (data) {
              this.snackbar.success('User Deleted Successfull');
              this.stores.dispatch(loadUsers());
            } else {
              this.snackbar.error('An error occured while deleting the user');
            }
          },
          error: (err) => {
            this.snackbar.error("'Something went wrong'");
          },
        });
      }
    });
  }
}
