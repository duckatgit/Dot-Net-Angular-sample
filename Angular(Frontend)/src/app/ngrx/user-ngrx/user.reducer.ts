import { createReducer, on } from '@ngrx/store';
import * as UserActions from './user.actions';
import { UserData } from '../../models/user.models';
import { todo } from '../../models/todo.models';

export interface UserState {
  users: UserData[];
  error: string | null;
}

const initialState: UserState = {
  users: [],
  error: null,
};

export const userReducer = createReducer(
  initialState,
  on(UserActions.loadUsersSuccess, (state, { users }) => ({
    ...state,
    users,
    error: null,
  })),
  on(UserActions.loadUsersFailure, (state, { error }) => ({ ...state, error }))
);
