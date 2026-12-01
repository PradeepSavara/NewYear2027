pipeline {

    agent any

    tools {
        nodejs 'NodeJS-22'
    }

    environment {
        CI = 'true'
    }

    stages {

        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Install Frontend Dependencies') {
            steps {
                dir('frontend') {
                    sh 'npm ci'
                }
            }
        }

        stage('Frontend Checks') {
            steps {
                dir('frontend') {
                    sh 'npm run lint'
                    sh 'npm run build'
                }
            }
        }

        stage('Backend Build') {
            steps {
                sh 'dotnet build backend/NewYear2027.Api/NewYear2027.Api.csproj --configuration Release'
            }
        }

        stage('Archive Frontend Build') {
            steps {
                archiveArtifacts artifacts: 'frontend/dist/**',
                                 fingerprint: true
            }
        }

    }

    post {
        success {
            echo 'React application built successfully!'
        }

        failure {
            echo 'React pipeline failed!'
        }
    }

}