import { api } from "../api/api";


import axios from "axios";
import { useEffect, useRef, useState } from "react";

export const getCronograma = () => api.get("/Clase/cronograma");
export const createClass = () => api.post("/Clase");