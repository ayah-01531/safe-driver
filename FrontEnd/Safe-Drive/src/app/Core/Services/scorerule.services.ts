import { HttpClient } from "@angular/common/http";
import { inject, Service } from "@angular/core";
import { environment } from "../../../environments/environment.development";
import { ScoreRules } from "../../Models/scorerules";
import { UpdateScoreRules } from "../../Models/updatescorerules";

@Service()
export class ScoreRuleServices{
    private http=inject(HttpClient);
private readonly baseUrl = `${environment.apiUrl}/ScoreRules`;
getallScoreRules(){
    return this.http.get<ScoreRules>(`${this.baseUrl}`);
}
updareScoreRules(id:number,score:UpdateScoreRules){
    return this.http.put<void>(`${this.baseUrl}/${id}`,score)
}
}