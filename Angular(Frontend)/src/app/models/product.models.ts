export interface Product {
  id: string;
  productName: string;
  description: string;
  price: number;
  createdDate: string;
  lastModifiedDate: string | null;
  isDeleted: boolean;
}

export interface IProductPayload {
  id?:string|null
  productName: string;
  description: string;
  price: number;
}

export interface ApiResponse<T> {
  data: {
    data: {
      statusCode: number;
      message: string | null;
      data: T[];
    };
  };
  success: boolean;
  errors: any[]; 
}

export interface IProductResponse {
  statusCode: number;
  success:number;
  message: string | null;
  data: Product;
}



export interface ICombinedResponse {
  data: {
    data: IProductResponse;
  };
  success:number
  errors:any
}
