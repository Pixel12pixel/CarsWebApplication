import type { CarRequest } from "./Car";

export interface CarFormValues extends CarRequest {
    featureIds: string[];
}
