import axios from "axios";

import { apiClient } from "../api/apiClient";
import type { Car, CarListItem } from "../models/Car";
import type { CarFormValues } from "../models/CarFormValues";
import type { CarPhoto } from "../models/CarPhoto";
import type { Feature } from "../models/Feature";

function createServiceError(error: unknown, defaultMessage: string): Error {
    if (axios.isAxiosError(error)) {
        if (error.response) {
            return new Error(
                `${defaultMessage} Status: ${error.response.status}.`,
                { cause: error },
            );
        }

        if (error.request) {
            return new Error("Brak odpowiedzi z serwera.", { cause: error });
        }

        return new Error(error.message, { cause: error });
    }

    if (error instanceof Error) {
        return new Error(error.message, { cause: error });
    }

    return new Error(defaultMessage);
}

function throwServiceError(error: unknown, message: string): never {
    if (axios.isCancel(error)) {
        throw error;
    }

    throw createServiceError(error, message);
}

export const carService = {
    async getAll(signal?: AbortSignal): Promise<CarListItem[]> {
        try {
            const response = await apiClient.get<{ cars: CarListItem[] }>(
                "/Cars",
                { signal },
            );
            return response.data.cars;
        } catch (error) {
            return throwServiceError(error, "Nie udało się pobrać samochodów.");
        }
    },

    async getById(id: string, signal?: AbortSignal): Promise<Car> {
        try {
            const response = await apiClient.get<Car>(`/Cars/${id}`, { signal });
            return response.data;
        } catch (error) {
            return throwServiceError(error, "Nie udało się pobrać samochodu.");
        }
    },

    async getFeatures(signal?: AbortSignal): Promise<Feature[]> {
        try {
            const response = await apiClient.get<{ features: Feature[] }>(
                "/Feature",
                { signal },
            );
            return response.data.features;
        } catch (error) {
            return throwServiceError(error, "Nie udało się pobrać wyposażenia.");
        }
    },

    async create(values: CarFormValues): Promise<Car> {
        try {
            const { featureIds, ...carData } = values;
            const response = await apiClient.post<{ id: string }>(
                "/Cars",
                carData,
            );
            await this.updateFeatures(response.data.id, featureIds);
            return await this.getById(response.data.id);
        } catch (error) {
            return throwServiceError(error, "Nie udało się utworzyć samochodu.");
        }
    },

    async update(id: string, values: CarFormValues): Promise<void> {
        try {
            const { featureIds, ...carData } = values;
            await apiClient.put(`/Cars/${id}`, carData);
            await this.updateFeatures(id, featureIds);
        } catch (error) {
            return throwServiceError(error, "Nie udało się zaktualizować samochodu.");
        }
    },

    async delete(id: string): Promise<void> {
        try {
            await apiClient.delete(`/Cars/${id}`);
        } catch (error) {
            return throwServiceError(error, "Nie udało się usunąć samochodu.");
        }
    },

    async updateFeatures(carId: string, featureIds: string[]): Promise<void> {
        try {
            await apiClient.put(`/Cars/${carId}/features`, {
                features: featureIds,
            });
        } catch (error) {
            return throwServiceError(
                error,
                "Nie udało się zaktualizować wyposażenia.",
            );
        }
    },

    async uploadPhoto(carId: string, file: File): Promise<CarPhoto> {
        try {
            const formData = new FormData();
            formData.append("file", file);
            const response = await apiClient.post<CarPhoto>(
                `/Cars/${carId}/photos`,
                formData,
            );
            return response.data;
        } catch (error) {
            return throwServiceError(error, "Nie udało się wysłać zdjęcia.");
        }
    },

    async deletePhoto(carId: string, photoId: string): Promise<void> {
        try {
            await apiClient.delete(`/Cars/${carId}/photos/${photoId}`);
        } catch (error) {
            return throwServiceError(error, "Nie udało się usunąć zdjęcia.");
        }
    },
};
