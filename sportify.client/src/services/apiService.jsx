import { api } from "../api/api";


import axios from "axios";
import { useEffect, useRef, useState } from "react";

export const getCronograma = (actividad) => api.get(`/Clase/cronograma/${actividad}`);

// Temporal pasado como parametro idUsuario
export const getProximasClases = (idUsuario) => api.get(`/turno/proximos/${idUsuario}`);



export const createClass = () => api.post("/Clase");