import { inject, Service } from '@angular/core';
import { environment } from '../../../environments/environment';
import { paginatedResponse } from '../../Models/pagintedResponse';
import { HttpClient } from '@angular/common/http';
import { user } from '../../Models/users';
@Service()
export class UsersServices{
private http=inject(HttpClient);
private readonly baseUrl = `${environment.apiUrl}/admin/users`;
 getallStudents(page: number = 1, pageSize: number = 10) {
        {
            return this.http.get<paginatedResponse<user>>(this.baseUrl,
                {
                    params:
                    {
                        Page: page,
                        PageSize: pageSize
                    }
                })
                ;
        }
    }



}
