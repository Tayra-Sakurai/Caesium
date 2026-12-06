# Caesium

Welcome to Caesium!

This is an application software built with WinUI and Windows App SDK.

This features the automatic transcription by local LLM and question generations and suggestions.

## Table of Contents

- [Core Features](#core-features)
- [Installation](#installation)
  * [System Requirements](#system-requirements)
  * [Installation Steps](#installation-steps)
- [Usage and Documentations](#usage-and-documentations)
  * [Taking Notes](#taking-notes)
  * [Generating Questions](#generating-questions)
- [License and Liabilities](#license-and-liabilities)

## Core Features

Core features of this application are:

- **Taking Notes**: This application transcribes the audio data of the lecture and take notes of that with local LLM powered by [Ollama](https://ollama.com/).
- **Generating Questions**: This application also generates the questions to be asked based on the class.

## Installation

### System Requirements

The operating system must be Windows 11 because this application uses Windows-specific features such as Windows App SDK and WinUI.
Your computer also must be supported for .NET 11 (istallation is not required).

- **Operating System**: Windows 11 22H2 or later

### Installation Steps

<!--Please replace text of `repo-name` in the link URL to the actual repository name.-->

This application has a self-signed certification file.

To install this App, please install the certification file into **your machine's trusted stores**.
The certification file is on the [release page](https://github.com/Tayra-Sakurai/Caesium/releases) along with the MSIX installer.

## Usage and Documentations

<!--
Uncomment the following paragraph if you have a valid documentations.

=====================================================

Please refer to the [official documentations](https://tayra-sakurai.github.io/repo-name) for detailed guides and references.
-->

### Taking Notes

Once you press the "Take Notes" button, this application automatically listens to the lecture with Whisper and take notes of the lecture with local LLM. You can always stop recording by pressing the "Stop" button.

### Generating Questions

You can generate questions to ask the professor for with this app based on selected note.

## License and Liabilities

This application is an assistant application for students<br />
Copyright &copy; 2026 Tayra Sakurai

This program is free software: you can redistribute it and/or modify it under the terms of the GNU Affero General Public License as published by the Free Software Foundation, either version 3 of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License along with this program. If not, see <https://www.gnu.org/licenses/>.
