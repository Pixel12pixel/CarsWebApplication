import { useEffect } from "react";
import { useQuery } from "@tanstack/react-query";
import { useForm } from "react-hook-form";

import type { Car } from "../models/Car";
import type { CarFormValues } from "../models/CarFormValues";
import { queryKeys } from "../queries/queryKeys";
import { carService } from "../Services/carService";

interface Props {
    initialData?: Car;
    onSubmit: (values: CarFormValues) => void;
    submitText: string;
    isSubmitting: boolean;
}

const defaultValues: CarFormValues = {
    brand: "",
    model: "",
    doorsNumber: 5,
    luggageCapacity: 400,
    engineCapacity: 1600,
    fuelType: "Petrol",
    productionDate: "",
    averageFuelConsumption: 6,
    featureIds: [],
};

export default function CarForm({
    initialData,
    onSubmit,
    submitText,
    isSubmitting,
}: Props) {
    const {
        register,
        handleSubmit,
        reset,
        formState: { errors },
    } = useForm<CarFormValues>({ defaultValues });

    const {
        data: features = [],
        isPending: featuresPending,
        isError: featuresError,
        error: featuresErrorDetails,
    } = useQuery({
        queryKey: queryKeys.features,
        queryFn: ({ signal }) => carService.getFeatures(signal),
    });

    useEffect(() => {
        if (!initialData) {
            return;
        }

        reset({
            brand: initialData.brand,
            model: initialData.model,
            doorsNumber: initialData.doorsNumber,
            luggageCapacity: initialData.luggageCapacity,
            engineCapacity: initialData.engineCapacity,
            fuelType: initialData.fuelType,
            productionDate: initialData.productionDate.slice(0, 10),
            averageFuelConsumption: initialData.averageFuelConsumption,
            featureIds: initialData.features.map((feature) => feature.id),
        });
    }, [initialData, reset]);

    const isFeatureOptionsUnavailable = featuresPending || featuresError;

    return (
        <form className="car-form card p-4" onSubmit={handleSubmit(onSubmit)}>
            <div className="mb-3">
                <label className="form-label" htmlFor="brand">Marka</label>
                <input
                    className="form-control"
                    id="brand"
                    {...register("brand", {
                        required: "Marka jest wymagana",
                        minLength: {
                            value: 2,
                            message: "Marka musi mieć co najmniej 2 znaki",
                        },
                    })}
                />
                {errors.brand && (
                    <p className="text-danger">{errors.brand.message}</p>
                )}
            </div>

            <div className="mb-3">
                <label className="form-label" htmlFor="model">Model</label>
                <input
                    className="form-control"
                    id="model"
                    {...register("model", {
                        required: "Model jest wymagany",
                        minLength: {
                            value: 1,
                            message: "Podaj model samochodu",
                        },
                    })}
                />
                {errors.model && (
                    <p className="text-danger">{errors.model.message}</p>
                )}
            </div>

            <div className="mb-3">
                <label className="form-label" htmlFor="doorsNumber">
                    Liczba drzwi
                </label>
                <input
                    className="form-control"
                    id="doorsNumber"
                    type="number"
                    {...register("doorsNumber", {
                        valueAsNumber: true,
                        required: "Podaj liczbę drzwi",
                        min: { value: 2, message: "Minimum 2 drzwi" },
                        max: { value: 5, message: "Maksimum 5 drzwi" },
                    })}
                />
                {errors.doorsNumber && (
                    <p className="text-danger">{errors.doorsNumber.message}</p>
                )}
            </div>

            <div className="mb-3">
                <label className="form-label" htmlFor="luggageCapacity">
                    Pojemność bagażnika [l]
                </label>
                <input
                    className="form-control"
                    id="luggageCapacity"
                    type="number"
                    {...register("luggageCapacity", {
                        valueAsNumber: true,
                        required: "Podaj pojemność bagażnika",
                        min: { value: 0, message: "Wartość nie może być ujemna" },
                    })}
                />
                {errors.luggageCapacity && (
                    <p className="text-danger">{errors.luggageCapacity.message}</p>
                )}
            </div>

            <div className="mb-3">
                <label className="form-label" htmlFor="engineCapacity">
                    Pojemność silnika [cm³]
                </label>
                <input
                    className="form-control"
                    id="engineCapacity"
                    type="number"
                    {...register("engineCapacity", {
                        valueAsNumber: true,
                        required: "Podaj pojemność silnika",
                        min: { value: 1, message: "Wartość musi być dodatnia" },
                    })}
                />
                {errors.engineCapacity && (
                    <p className="text-danger">{errors.engineCapacity.message}</p>
                )}
            </div>

            <div className="mb-3">
                <label className="form-label" htmlFor="fuelType">
                    Rodzaj paliwa
                </label>
                <select
                    className="form-select"
                    id="fuelType"
                    {...register("fuelType", { required: "Wybierz rodzaj paliwa" })}
                >
                    <option value="Petrol">Benzyna</option>
                    <option value="Diesel">Diesel</option>
                    <option value="Hybrid">Hybryda</option>
                    <option value="Electric">Elektryczny</option>
                    <option value="LPG">LPG</option>
                </select>
                {errors.fuelType && (
                    <p className="text-danger">{errors.fuelType.message}</p>
                )}
            </div>

            <div className="mb-3">
                <label className="form-label" htmlFor="productionDate">
                    Data produkcji
                </label>
                <input
                    className="form-control"
                    id="productionDate"
                    type="date"
                    {...register("productionDate", {
                        required: "Podaj datę produkcji",
                    })}
                />
                {errors.productionDate && (
                    <p className="text-danger">{errors.productionDate.message}</p>
                )}
            </div>

            <div className="mb-3">
                <label className="form-label" htmlFor="averageFuelConsumption">
                    Średnie spalanie [l/100 km]
                </label>
                <input
                    className="form-control"
                    id="averageFuelConsumption"
                    type="number"
                    step="1"
                    {...register("averageFuelConsumption", {
                        valueAsNumber: true,
                        required: "Podaj średnie spalanie",
                        min: { value: 1, message: "Wartość musi być dodatnia" },
                    })}
                />
                {errors.averageFuelConsumption && (
                    <p className="text-danger">
                        {errors.averageFuelConsumption.message}
                    </p>
                )}
            </div>

            <fieldset className="mb-4">
                <legend className="form-label">Wyposażenie</legend>
                {featuresPending && <p>Ładowanie wyposażenia...</p>}
                {featuresError && (
                    <p className="text-danger">{featuresErrorDetails.message}</p>
                )}
                {!isFeatureOptionsUnavailable && (
                    <div className="row row-cols-1 row-cols-sm-2 g-2">
                        {features.map((feature) => (
                            <div className="col" key={feature.id}>
                                <label className="form-check feature-option">
                                    <input
                                        className="form-check-input"
                                        type="checkbox"
                                        value={feature.id}
                                        {...register("featureIds")}
                                    />
                                    <span className="form-check-label">
                                        {feature.name}
                                    </span>
                                </label>
                            </div>
                        ))}
                    </div>
                )}
            </fieldset>

            <button
                className="btn btn-primary"
                type="submit"
                disabled={isSubmitting || isFeatureOptionsUnavailable}
            >
                {submitText}
            </button>
        </form>
    );
}
