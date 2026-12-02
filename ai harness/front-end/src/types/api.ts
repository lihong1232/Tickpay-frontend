export const ResultCode = {
  Success: 1,
  Faild: 2,
  BadRequest: 3,
} as const;

export interface ApiResult<T> {
  value: T;
  code: (typeof ResultCode)[keyof typeof ResultCode];
  message: string;
}

export interface PageObject<T> {
  pageIndex: number;
  totalCount: number;
  pageSize: number;
  items: T[];
}
