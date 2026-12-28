import { inject, Service } from '@angular/core';
import { environment } from '../../../environments/environment';
import { paginatedResponse } from '../../Models/pagintedResponse';
import { HttpClient } from '@angular/common/http';
import { vehicles } from '../../Models/vehicles';
import { updateVehucles } from '../../Models/updateVehicles';
import { CreateVehicles } from '../../Models/CreateVehicles';
@Service()
export class VehiclesServices{
private http=inject(HttpClient);
private readonly baseUrl = `${environment.apiUrl}/Vehicles`;
 getallStudents(page: number = 1, pageSize: number = 10) {
        {
            return this.http.get<paginatedResponse<vehicles>>(this.baseUrl,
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
    createVehicles(vehicles:CreateVehicles )
    {
    return this.http.post<vehicles>( `${this.baseUrl}`,vehicles);
    }


    getVehiclesById(id:number){
    return this.http.get<vehicles>( `${this.baseUrl}/${id}`);


    }
    updateVehicles(id:number,vehicle:updateVehucles)
    {
        return this.http.put<void>( `${this.baseUrl}/${id}`,vehicle);
        
    }
    deleteVehicle(id:number){
        return this .http.delete<void>( `${this.baseUrl}/${id}`);
    }



}
