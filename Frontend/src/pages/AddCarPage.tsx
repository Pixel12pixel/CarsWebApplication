import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useNavigate } from "react-router-dom";

import CarForm from "../components/CarForm";
import type { CarFormValues } from "../models/CarFormValues";
import { queryKeys } from "../queries/queryKeys";
import { carService } from "../Services/carService";

export default function AddCarPage() {
    const navigate = useNavigate();
    const queryClient = useQueryClient();

    const createMutation = useMutation({
        mutationFn: (values: CarFormValues) => carService.create(values),
        onSuccess: async (car) => {
            await queryClient.invalidateQueries({ queryKey: queryKeys.cars });
            navigate(`/cars/${car.id}`);
        },
    });

    return (
        <section>
            <h1>Dodaj samochód</h1>
            {createMutation.isError && (
                <p className="alert alert-danger">
                    {createMutation.error.message}
                </p>
            )}
            <CarForm
                onSubmit={(values) => createMutation.mutate(values)}
                submitText={createMutation.isPending ? "Zapisywanie..." : "Dodaj samochód"}
                isSubmitting={createMutation.isPending}
            />
        </section>
    );
}
