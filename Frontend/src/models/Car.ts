import type { CarPhoto } from "./CarPhoto";
import type { Feature } from "./Feature";

export type CarListItem = string;

export interface Car {
    id: string;
    brand: string;
    model: string;
    doorsNumber: number;
    luggageCapacity: number;
    engineCapacity: number;
    fuelType: string;
    productionDate: string;
    averageFuelConsumption: number;
    photos: CarPhoto[];
    features: Feature[];
}

export type CarRequest = Omit<Car, "id" | "photos" | "features">;