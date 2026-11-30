import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, map, Observable, of } from 'rxjs';
import {
  BaseResponse,
  ICombinedResponse,
  IUserList,
  IUserResponse,
  UserData,
} from '../models/user.models';
import { SnackbarService } from './snackbar.service';

@Injectable({
  providedIn: 'root',
})
export class UserServiceService {
  baseUrl = 'https://localhost:44374/api/';
  constructor(private http: HttpClient, private snackbar: SnackbarService) {}

  getUsers(): Observable<UserData[]> {
    return this.http
      .get<any>(`${this.baseUrl}User/get-all-users`)
      .pipe(map((response) => response.data.data.data));
  }

  getUserById(id: string): Observable<IUserList[]> {
    return this.http
      .get<ICombinedResponse>(`${this.baseUrl}User/get-user-by-id?id=${id}`)
      .pipe(
        map((response) => {
          if (response.success && response.data?.data) {
            return [response.data.data.data];
          } else {
            this.snackbar.error('Something went wrong');
            console.error('Error in response:', response.errors);
            return [];
          }
        }),
        catchError((error) => {
          this.snackbar.error('Something went wrong');
          console.error('Error fetching user data:', error);
          return of([]);
        })
      );
  }

  addUser(user: UserData): Observable<BaseResponse<IUserResponse>> {
    return this.http.post<BaseResponse<IUserResponse>>(
      `${this.baseUrl}User/add-update-user`,
      user
    );
  }

  updateUser(id: number, user: UserData): Observable<UserData> {
    return this.http.put<UserData>(`${this.baseUrl}/user/${id}`, user);
  }

  deleteUser(id: string): Observable<any> {
    return this.http.delete<any>(`${this.baseUrl}User/delete-user?id=${id}`);
  }
}
