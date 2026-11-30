export interface UserData {
  id: string;
  name: string;
  email: string;
  address: string;
  phoneNumber: string;
  statusCode:number
}

export interface BaseResponse<T> {
  success: boolean;
  errors: string[];
  data: T;
  statusCode:number
}

export interface IUserList {
  id: string;
  name: string;
  email: string;
  address: string;
  phoneNumber:number
  createdDate: string;
  lastModifiedDate: string | null;
  isDeleted: boolean;
  statusCode:number
  message:string
}

export interface IUserResponse {
  statusCode: number;
  success:number;
  message: string | null;
  data: IUserList;
}

export interface ICombinedResponse {
  data: {
    data: IUserResponse;
  };
  success:number
  errors:any
  message:string
}
